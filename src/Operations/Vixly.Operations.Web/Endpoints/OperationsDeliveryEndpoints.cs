using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Vixly.Operations.Application.UseCases.Delivery.BillOperationsDelivery;
using Vixly.Operations.Application.UseCases.Delivery.CancelOperationsDeliveryRoute;
using Vixly.Operations.Application.UseCases.Delivery.ChangeOperationsDeliveryRoute;
using Vixly.Operations.Application.UseCases.Delivery.GetMyOperationsDeliveryRoutes;
using Vixly.Operations.Application.UseCases.Delivery.GetOperationsDeliveries;
using Vixly.Operations.Application.UseCases.Delivery.GetOperationsDeliveryRoute;
using Vixly.Operations.Application.UseCases.Delivery.GetOperationsDeliverySettings;
using Vixly.Operations.Application.UseCases.Delivery.GetOperationsRunSheet;
using Vixly.Operations.Application.UseCases.Delivery.PlaceOperationsDeliveryStop;
using Vixly.Operations.Application.UseCases.Delivery.PlanOperationsDeliveryRoute;
using Vixly.Operations.Application.UseCases.Delivery.RecordOperationsDeliveryStop;
using Vixly.Operations.Application.UseCases.Delivery.ReturnOperationsDeliveryParcel;
using Vixly.Operations.Application.UseCases.Delivery.SaveOperationsDeliverySettings;
using Vixly.Operations.Application.UseCases.Delivery.SettleOperationsDeliveryRoute;
using Vixly.Operations.Application.UseCases.Delivery.StartOperationsDeliveryRoute;
using Vixly.Operations.Application.UseCases.SignIn.GetOperationsSignInBrand;
using Vixly.Operations.Domain.Delivery;
using Vixly.Operations.Domain.Pickup;
using Vixly.Operations.Resources;
using Vixly.Operations.Web.Components.Delivery;
using Vixly.Operations.Web.Security;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Web.Endpoints;

// =========================================================
// FILE: OperationsDeliveryEndpoints.cs
//
// PURPOSE:
// Home delivery (Slice 7 step 3): the delivery desk of a warehouse, a route with its stops and run sheet, a driver's routes, Settings → Delivery.
//
// RESPONSIBILITIES:
// - /staff/delivery (plan, return to sender), /staff/delivery/routes/{id} (change, start, record, settle, cancel, run sheet), /staff/drive, /staff/settings/delivery
//
// IMPORTANT NOTES:
// - Static forms with antiforgery and the form guard (ADR-0019); the use cases check every permission
// - The signature arrives as a PNG data address, the photo as a file; both are checked again by the use case
// =========================================================
public static class OperationsDeliveryEndpoints
{
    private const int SignatureFieldMax = 300_000;

    private const long PhotoMaxBytes = 10 * 1024 * 1024;

    public static IEndpointRouteBuilder MapOperationsDeliveryEndpoints(this IEndpointRouteBuilder endpoints)
    {
        ArgumentNullException.ThrowIfNull(endpoints);

        RouteGroupBuilder staff = endpoints.MapGroup("/staff").RequireAuthorization().RequireFormToken();

        staff.MapGet("/delivery", async (HttpContext http, Guid? warehouse, string? done, GetOperationsDeliveriesUseCase get, GetOperationsSignInBrandUseCase brand, OperationsErrorText errors,
            IStringLocalizer<OperationsText> texts) =>
            await DeskAsync(http, warehouse, null, done is "returned" or "billed" ? texts["ui.delivery.done." + done].Value : null, get, brand, errors));

        staff.MapPost("/delivery", async (HttpContext http, PlanOperationsDeliveryRouteUseCase plan, GetOperationsDeliveriesUseCase get, GetOperationsSignInBrandUseCase brand,
            OperationsErrorText errors) =>
        {
            IFormCollection form = await http.Request.ReadFormAsync(http.RequestAborted);
            Guid? warehouse = Guid.TryParse(form["warehouse"].ToString(), out Guid at) ? at : null;

            if (!DateOnly.TryParseExact(form["date"].ToString(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateOnly date))
            {
                return await DeskAsync(http, warehouse, OperationsDeliveryErrors.DateInvalid, null, get, brand, errors);
            }

            PlanOperationsDeliveryRouteResponse response = await plan.ExecuteAsync(OperationsCurrentUser.Context(http), new PlanOperationsDeliveryRouteRequest
            {
                WarehouseId = warehouse ?? Guid.Empty,
                ServiceDate = date,
                DriverUserId = Guid.TryParse(form["driver"].ToString(), out Guid driver) ? driver : null,
                DriverName = form["driverName"].ToString(),
                ShipmentIds = Ids(form["shipments"]),
                PickupIds = Ids(form["pickups"]),
                RequestKey = Guid.TryParseExact(form["key"].ToString(), "N", out Guid key) ? key : null
            }, http.RequestAborted);
            return response.Succeeded
                ? Results.Redirect("/staff/delivery/routes/" + response.RouteId + "?done=planned")
                : await DeskAsync(http, warehouse, response.Error, null, get, brand, errors);
        });

        staff.MapPost("/delivery/bill", async (HttpContext http, [FromForm] string? warehouse, [FromForm] string? shipment, [FromForm] string? duties, [FromForm] string? localTax,
            [FromForm] string? localFee, [FromForm] string? key, BillOperationsDeliveryUseCase bill, GetOperationsDeliveriesUseCase get, GetOperationsSignInBrandUseCase brand,
            OperationsErrorText errors, IStringLocalizer<OperationsText> texts) =>
        {
            Guid? at = Guid.TryParse(warehouse, out Guid parsed) ? parsed : null;

            if (!Amount(duties, out decimal? dutiesAmount) || !Amount(localTax, out decimal? taxAmount) || !Amount(localFee, out decimal? feeAmount))
            {
                return await DeskAsync(http, at, OperationsPickupErrors.AmountInvalid, null, get, brand, errors);
            }

            BillOperationsDeliveryResponse response = await bill.ExecuteAsync(OperationsCurrentUser.Context(http), new BillOperationsDeliveryRequest
            {
                WarehouseId = at ?? Guid.Empty, ShipmentId = Guid.TryParse(shipment, out Guid shipmentId) ? shipmentId : Guid.Empty, Duties = dutiesAmount, LocalTax = taxAmount,
                LocalFee = feeAmount, RequestKey = Guid.TryParseExact(key, "N", out Guid billKey) ? billKey : null
            }, http.RequestAborted);
            return response.Succeeded
                ? Results.Redirect("/staff/delivery?warehouse=" + at + "&done=billed")
                : await DeskAsync(http, at, response.Error, null, get, brand, errors);
        });

        staff.MapPost("/delivery/returns/{parcelId:guid}", async (HttpContext http, Guid parcelId, [FromForm] string? warehouse, [FromForm] string? note, ReturnOperationsDeliveryParcelUseCase send,
            GetOperationsDeliveriesUseCase get, GetOperationsSignInBrandUseCase brand, OperationsErrorText errors) =>
        {
            Guid? at = Guid.TryParse(warehouse, out Guid parsed) ? parsed : null;
            ReturnOperationsDeliveryParcelResponse response = await send.ExecuteAsync(OperationsCurrentUser.Context(http), new ReturnOperationsDeliveryParcelRequest
            {
                WarehouseId = at ?? Guid.Empty, ParcelId = parcelId, Note = note
            }, http.RequestAborted);
            return response.Succeeded ? Results.Redirect("/staff/delivery?warehouse=" + at + "&done=returned") : await DeskAsync(http, at, response.Error, null, get, brand, errors);
        });

        staff.MapGet("/delivery/routes/{routeId:guid}", async (HttpContext http, Guid routeId, string? done, GetOperationsDeliveryRouteUseCase get, GetOperationsSignInBrandUseCase brand,
            OperationsErrorText errors, IStringLocalizer<OperationsText> texts) =>
            await RouteAsync(http, routeId, null, done is "planned" or "changed" or "ordered" or "placed" or "started" or "recorded" or "settled" or "cancelled" ? texts["ui.delivery.done." + done].Value : null, get, brand,
                errors));

        staff.MapGet("/delivery/routes/{routeId:guid}/sheet", async (HttpContext http, Guid routeId, GetOperationsRunSheetUseCase sheet) =>
        {
            GetOperationsRunSheetResponse response = await sheet.ExecuteAsync(OperationsCurrentUser.Context(http), new GetOperationsRunSheetRequest { RouteId = routeId }, http.RequestAborted);
            return response.Succeeded ? OperationsStaffResults.File(http, response.Pdf, "application/pdf", null) : Results.NotFound();
        });

        staff.MapPost("/delivery/routes/{routeId:guid}/stops", async (HttpContext http, Guid routeId, ChangeOperationsDeliveryRouteUseCase change, GetOperationsDeliveryRouteUseCase get,
            GetOperationsSignInBrandUseCase brand, OperationsErrorText errors) =>
        {
            IFormCollection form = await http.Request.ReadFormAsync(http.RequestAborted);
            Guid? stop = Guid.TryParse(form["stop"].ToString(), out Guid stopId) ? stopId : null;
            string action = form["action"].ToString();
            ChangeOperationsDeliveryRouteResponse response = await change.ExecuteAsync(OperationsCurrentUser.Context(http), new ChangeOperationsDeliveryRouteRequest
            {
                RouteId = routeId,
                AddShipmentIds = action == "add" ? Ids(form["shipments"]) : Array.Empty<Guid>(),
                AddPickupIds = action == "add" ? Ids(form["pickups"]) : Array.Empty<Guid>(),
                RemoveStopId = action == "remove" ? stop : null,
                MoveStopId = action is "up" or "down" ? stop : null,
                Up = action == "up",
                Order = action == "order"
            }, http.RequestAborted);
            return Step(routeId, action == "order" ? "ordered" : "changed", response.Error) ?? await RouteAsync(http, routeId, response.Error, null, get, brand, errors);
        });

        // Driver app (2026-12-10, section 13.3): the phone's push token for the person signed in, and forgetting it at sign-out.
        staff.MapPost("/app/push", async (HttpContext http, [FromForm] string? token, [FromForm] string? platform,
            Vixly.Operations.Application.UseCases.Account.RegisterMyOperationsPushToken.RegisterMyOperationsPushTokenUseCase register) =>
        {
            http.Response.Headers.CacheControl = "no-store";
            return Results.Json(new { ok = (await register.ExecuteAsync(OperationsCurrentUser.Context(http),
                new Vixly.Operations.Application.UseCases.Account.RegisterMyOperationsPushToken.RegisterMyOperationsPushTokenRequest { Token = token, Platform = platform },
                http.RequestAborted)).Succeeded });
        });

        staff.MapPost("/app/push/forget", async (HttpContext http, [FromForm] string? token,
            Vixly.Operations.Application.UseCases.Account.ForgetMyOperationsPushToken.ForgetMyOperationsPushTokenUseCase forget) =>
        {
            http.Response.Headers.CacheControl = "no-store";
            return Results.Json(new { ok = (await forget.ExecuteAsync(OperationsCurrentUser.Context(http),
                new Vixly.Operations.Application.UseCases.Account.ForgetMyOperationsPushToken.ForgetMyOperationsPushTokenRequest { Token = token }, http.RequestAborted)).Succeeded });
        });

        // Driver and customer apps design 2026-12-10, section 4.1: put a stop on the map by hand.
        staff.MapGet("/delivery/routes/{routeId:guid}/stops/{stopId:guid}/place", async (HttpContext http, Guid routeId, Guid stopId, GetOperationsDeliveryRouteUseCase get,
            GetOperationsSignInBrandUseCase brand, OperationsErrorText errors) =>
            await PlaceAsync(http, routeId, stopId, null, null, null, get, brand, errors));

        staff.MapPost("/delivery/routes/{routeId:guid}/stops/{stopId:guid}/place", async (HttpContext http, Guid routeId, Guid stopId, [FromForm] string? latitude,
            [FromForm] string? longitude, PlaceOperationsDeliveryStopUseCase place, GetOperationsDeliveryRouteUseCase get, GetOperationsSignInBrandUseCase brand, OperationsErrorText errors) =>
        {
            if (!decimal.TryParse(latitude, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out decimal lat)
                || !decimal.TryParse(longitude, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out decimal lng))
            {
                return await PlaceAsync(http, routeId, stopId, Vixly.Operations.Domain.Locations.OperationsLocationErrors.PlaceInvalid, null, null, get, brand, errors);
            }

            PlaceOperationsDeliveryStopResponse response = await place.ExecuteAsync(OperationsCurrentUser.Context(http), new PlaceOperationsDeliveryStopRequest
            {
                RouteId = routeId, StopId = stopId, Latitude = lat, Longitude = lng
            }, http.RequestAborted);
            return response.Succeeded
                ? Results.Redirect("/staff/delivery/routes/" + routeId + "?done=placed#stop-" + stopId.ToString("N"))
                : await PlaceAsync(http, routeId, stopId, response.Error, lat, lng, get, brand, errors);
        });

        staff.MapPost("/delivery/routes/{routeId:guid}/start", async (HttpContext http, Guid routeId, StartOperationsDeliveryRouteUseCase start, GetOperationsDeliveryRouteUseCase get,
            GetOperationsSignInBrandUseCase brand, OperationsErrorText errors) =>
        {
            Error? error = (await start.ExecuteAsync(OperationsCurrentUser.Context(http), new StartOperationsDeliveryRouteRequest
            {
                RouteId = routeId, PortalSlug = OperationsStaffResults.PortalSlug(http)
            }, http.RequestAborted)).Error;
            return Step(routeId, "started", error) ?? await RouteAsync(http, routeId, error, null, get, brand, errors);
        });

        staff.MapPost("/delivery/routes/{routeId:guid}/cancel", async (HttpContext http, Guid routeId, [FromForm] string? reason, CancelOperationsDeliveryRouteUseCase cancel,
            GetOperationsDeliveryRouteUseCase get, GetOperationsSignInBrandUseCase brand, OperationsErrorText errors) =>
        {
            Error? error = (await cancel.ExecuteAsync(OperationsCurrentUser.Context(http), new CancelOperationsDeliveryRouteRequest { RouteId = routeId, Reason = reason }, http.RequestAborted)).Error;
            return Step(routeId, "cancelled", error) ?? await RouteAsync(http, routeId, error, null, get, brand, errors);
        });

        staff.MapPost("/delivery/routes/{routeId:guid}/settle", async (HttpContext http, Guid routeId, [FromForm] string? handedIn, [FromForm] string? note,
            SettleOperationsDeliveryRouteUseCase settle, GetOperationsDeliveryRouteUseCase get, GetOperationsSignInBrandUseCase brand, OperationsErrorText errors) =>
        {
            if (!Amount(handedIn, out decimal? amount) || amount is null)
            {
                return await RouteAsync(http, routeId, OperationsDeliveryErrors.CashInvalid, null, get, brand, errors);
            }

            Error? error = (await settle.ExecuteAsync(OperationsCurrentUser.Context(http), new SettleOperationsDeliveryRouteRequest
            {
                RouteId = routeId, HandedIn = amount.Value, Note = note
            }, http.RequestAborted)).Error;
            return Step(routeId, "settled", error) ?? await RouteAsync(http, routeId, error, null, get, brand, errors);
        });

        staff.MapPost("/delivery/routes/{routeId:guid}/stops/{stopId:guid}", async (HttpContext http, Guid routeId, Guid stopId, RecordOperationsDeliveryStopUseCase record,
            Vixly.Operations.Application.UseCases.Delivery.RecordOperationsPickupStop.RecordOperationsPickupStopUseCase pickup,
            GetOperationsDeliveryRouteUseCase get, GetOperationsSignInBrandUseCase brand, OperationsErrorText errors) =>
        {
            (RecordOperationsDeliveryStopRequest? request, Error? invalid) = await ReadStopAsync(http, routeId, stopId);

            if (request is null)
            {
                return await RouteAsync(http, routeId, invalid, null, get, brand, errors);
            }

            Error? refused = await RecordAnyAsync(http, request, record, pickup);
            return refused is null
                ? Results.Redirect("/staff/delivery/routes/" + routeId + "?done=recorded#stop-" + stopId.ToString("N"))
                : await RouteAsync(http, routeId, refused, null, get, brand, errors);
        }).WithMetadata(new Vixly.Operations.Web.Hosting.OperationsUploadLimit(PhotoMaxBytes + SignatureFieldMax + (64 * 1024)))
            .WithFormOptions(multipartBodyLengthLimit: PhotoMaxBytes + SignatureFieldMax + (64 * 1024));

        // Slice 12C (owner H-5): the driver's phone sends where it is while the route is out; the map reads the way so far.
        staff.MapPost("/delivery/routes/{routeId:guid}/position", async (HttpContext http, Guid routeId,
            Vixly.Operations.Application.UseCases.Delivery.RecordOperationsDriverPosition.RecordOperationsDriverPositionUseCase record) =>
        {
            IFormCollection form = await http.Request.ReadFormAsync(http.RequestAborted);
            System.Globalization.CultureInfo invariant = System.Globalization.CultureInfo.InvariantCulture;

            if (!decimal.TryParse(form["lat"].ToString(), System.Globalization.NumberStyles.Float, invariant, out decimal latitude)
                || !decimal.TryParse(form["lng"].ToString(), System.Globalization.NumberStyles.Float, invariant, out decimal longitude))
            {
                return Results.Json(new { ok = false, stop = true });
            }

            Vixly.Operations.Application.UseCases.Delivery.RecordOperationsDriverPosition.RecordOperationsDriverPositionResponse response = await record.ExecuteAsync(
                OperationsCurrentUser.Context(http), new Vixly.Operations.Application.UseCases.Delivery.RecordOperationsDriverPosition.RecordOperationsDriverPositionRequest
                {
                    RouteId = routeId,
                    Latitude = latitude,
                    Longitude = longitude,
                    AccuracyMeters = int.TryParse(form["accuracy"].ToString(), System.Globalization.NumberStyles.Integer, invariant, out int accuracy) ? accuracy : 0,
                    TakenUtc = DateTimeOffset.TryParse(form["at"].ToString(), invariant, System.Globalization.DateTimeStyles.AssumeUniversal, out DateTimeOffset at) ? at : null,
                    PortalSlug = OperationsStaffResults.PortalSlug(http)
                }, http.RequestAborted);

            // Not the driver, or the route is back: the phone stops sending.
            return Results.Json(new { ok = response.Succeeded, stop = !response.Succeeded });
        });

        staff.MapGet("/delivery/routes/{routeId:guid}/map", async (HttpContext http, Guid routeId,
            Vixly.Operations.Application.UseCases.Delivery.GetOperationsRouteMap.GetOperationsRouteMapUseCase get) =>
        {
            Vixly.Operations.Application.UseCases.Delivery.GetOperationsRouteMap.GetOperationsRouteMapResponse response = await get.ExecuteAsync(OperationsCurrentUser.Context(http),
                new Vixly.Operations.Application.UseCases.Delivery.GetOperationsRouteMap.GetOperationsRouteMapRequest { RouteId = routeId }, http.RequestAborted);
            http.Response.Headers.CacheControl = "no-store";

            return response.Map is { } map
                ? Results.Json(new
                {
                    points = map.Points.Select(point => new { lat = point.Latitude, lng = point.Longitude, accuracy = point.AccuracyMeters, at = point.TakenUtc }),
                    next = map.NextStop,
                    address = map.NextAddress
                })
                : Results.NotFound();
        });

        // Slice 12B (owner H-4): the same stop sent by the phone, now or later; answers in JSON so the phone keeps or drops it.
        staff.MapPost("/delivery/routes/{routeId:guid}/stops/{stopId:guid}/sync", async (HttpContext http, Guid routeId, Guid stopId, RecordOperationsDeliveryStopUseCase record,
            Vixly.Operations.Application.UseCases.Delivery.RecordOperationsPickupStop.RecordOperationsPickupStopUseCase pickup, OperationsErrorText errors) =>
        {
            (RecordOperationsDeliveryStopRequest? request, Error? invalid) = await ReadStopAsync(http, routeId, stopId);
            Error? refused = request is null ? invalid : await RecordAnyAsync(http, request, record, pickup);
            http.Response.Headers.CacheControl = "no-store";

            return refused is null
                ? Results.Json(new { ok = true })
                : Results.Json(new { ok = false, error = errors.Describe(refused) });
        }).WithMetadata(new Vixly.Operations.Web.Hosting.OperationsUploadLimit(PhotoMaxBytes + SignatureFieldMax + (64 * 1024)))
            .WithFormOptions(multipartBodyLengthLimit: PhotoMaxBytes + SignatureFieldMax + (64 * 1024));

        staff.MapGet("/drive", async (HttpContext http, GetMyOperationsDeliveryRoutesUseCase get, GetOperationsSignInBrandUseCase brand, OperationsErrorText errors) =>
        {
            GetMyOperationsDeliveryRoutesResponse response = await get.ExecuteAsync(OperationsCurrentUser.Context(http), new GetMyOperationsDeliveryRoutesRequest(), http.RequestAborted);
            return OperationsStaffResults.Page<DrivePage>(http, new
            {
                Company = await OperationsStaffResults.CompanyAsync(http, brand),
                response.Routes,
                Error = errors.Describe(response.Error)
            });
        });

        staff.MapGet("/settings/delivery", async (HttpContext http, string? done, GetOperationsDeliverySettingsUseCase get, GetOperationsSignInBrandUseCase brand, OperationsErrorText errors,
            IStringLocalizer<OperationsText> texts) =>
            await SettingsAsync(http, null, done == "1" ? texts["ui.staff.done.saved"].Value : null, get, brand, errors));

        // Driver and customer apps (2026-12-10, A-13, A-14): the "driver is N minutes away" notice.
        staff.MapPost("/settings/delivery/nearby", async (HttpContext http, [FromForm] string? on, [FromForm] string? minutes, [FromForm] string? channel,
            Vixly.Operations.Application.UseCases.Delivery.SaveOperationsDriverNearbySettings.SaveOperationsDriverNearbySettingsUseCase save, GetOperationsDeliverySettingsUseCase get,
            GetOperationsSignInBrandUseCase brand, OperationsErrorText errors) =>
        {
            Vixly.Operations.Application.UseCases.Delivery.SaveOperationsDriverNearbySettings.SaveOperationsDriverNearbySettingsResponse response = await save.ExecuteAsync(
                OperationsCurrentUser.Context(http), new Vixly.Operations.Application.UseCases.Delivery.SaveOperationsDriverNearbySettings.SaveOperationsDriverNearbySettingsRequest
                {
                    On = on == "true",
                    Minutes = int.TryParse(minutes, System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out int value) ? value : 0,
                    Channel = Enum.TryParse(channel, false, out OperationsDriverNearbyChannel way) && Enum.IsDefined(way) ? way : 0
                }, http.RequestAborted);
            return response.Succeeded ? Results.Redirect("/staff/settings/delivery?done=1#nearby") : await SettingsAsync(http, response.Error, null, get, brand, errors);
        });

        staff.MapPost("/settings/delivery", async (HttpContext http, SaveOperationsDeliverySettingsUseCase save, GetOperationsDeliverySettingsUseCase get, GetOperationsSignInBrandUseCase brand,
            OperationsErrorText errors) =>
        {
            IFormCollection form = await http.Request.ReadFormAsync(http.RequestAborted);
            OperationsDeliveryProofs proofs = OperationsDeliveryProofs.None;

            foreach (string? value in form["proofs"])
            {
                if (Enum.TryParse(value, false, out OperationsDeliveryProofs proof) && proof is OperationsDeliveryProofs.Signature or OperationsDeliveryProofs.Photo or OperationsDeliveryProofs.Id
                    or OperationsDeliveryProofs.Code)
                {
                    proofs |= proof;
                }
            }

            if (!int.TryParse(form["tries"].ToString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int tries)
                || !Enum.TryParse(form["recording"].ToString(), false, out OperationsDeliveryRecording recording)
                || !Enum.TryParse(form["afterFailed"].ToString(), false, out OperationsAfterFailedDelivery afterFailed))
            {
                return await SettingsAsync(http, OperationsDeliveryErrors.SettingsInvalid, null, get, brand, errors);
            }

            SaveOperationsDeliverySettingsResponse response = await save.ExecuteAsync(OperationsCurrentUser.Context(http), new SaveOperationsDeliverySettingsRequest
            {
                Recording = recording, CashOnDelivery = form["cash"].ToString() == "true", Tries = tries, AfterFailed = afterFailed, Proofs = proofs, Emails = form["emails"].ToString() == "true"
            }, http.RequestAborted);
            return response.Succeeded ? Results.Redirect("/staff/settings/delivery?done=1") : await SettingsAsync(http, response.Error, null, get, brand, errors);
        });

        return endpoints;
    }

    private static IReadOnlyList<Guid> Ids(Microsoft.Extensions.Primitives.StringValues values) =>
        values.Select(value => Guid.TryParse(value, out Guid id) ? id : Guid.Empty).Where(id => id != Guid.Empty).Distinct().Take(200).ToList();

    private static IResult? Step(Guid routeId, string done, Error? error) => error is null ? Results.Redirect("/staff/delivery/routes/" + routeId + "?done=" + done) : null;

    // An amount typed with a dot, or nothing.
    private static bool Amount(string? text, out decimal? amount)
    {
        amount = null;

        if (string.IsNullOrWhiteSpace(text))
        {
            return true;
        }

        if (decimal.TryParse(text.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out decimal value))
        {
            amount = value;
            return true;
        }

        return false;
    }

    private static async Task<IResult> DeskAsync(HttpContext http, Guid? warehouse, Error? error, string? info, GetOperationsDeliveriesUseCase get, GetOperationsSignInBrandUseCase brand,
        OperationsErrorText errors)
    {
        GetOperationsDeliveriesResponse response = await get.ExecuteAsync(OperationsCurrentUser.Context(http), new GetOperationsDeliveriesRequest { WarehouseId = warehouse }, http.RequestAborted);
        return OperationsStaffResults.Page<DeliveriesPage>(http, new
        {
            Company = await OperationsStaffResults.CompanyAsync(http, brand),
            response.Warehouses,
            response.WarehouseId,
            response.Today,
            response.Waiting,
            response.Pickups,
            response.Routes,
            response.Returns,
            response.Drivers,
            response.Recording,
            response.CashOnDelivery,
            response.DestinationCharges,
            Error = errors.Describe(error ?? response.Error),
            Info = info
        });
    }

    // The stop's form: the outcome, the proofs, the cash and, from the phone (Slice 12B), when it happened.
    private static async Task<(RecordOperationsDeliveryStopRequest? Request, Error? Invalid)> ReadStopAsync(HttpContext http, Guid routeId, Guid stopId)
    {
        IFormCollection form = await http.Request.ReadFormAsync(http.RequestAborted);
        string drawn = form["signature"].ToString();
        byte[]? signature = null;
        if (drawn.Length is > 0 and <= SignatureFieldMax && drawn.StartsWith("data:image/png;base64,", StringComparison.Ordinal))
        {
            try
            {
                signature = Convert.FromBase64String(drawn["data:image/png;base64,".Length..]);
            }
            catch (FormatException)
            {
                signature = Array.Empty<byte>();
            }
        }
        else if (drawn.Length > 0)
        {
            signature = Array.Empty<byte>();
        }

        byte[]? photo = null;

        if (form.Files.GetFile("photo") is { Length: > 0 } file)
        {
            if (file.Length > PhotoMaxBytes)
            {
                return (null, OperationsPickupErrors.PhotoRequired);
            }

            using MemoryStream buffer = new();
            await file.CopyToAsync(buffer, http.RequestAborted);
            photo = buffer.ToArray();
        }

        if (!Amount(form["cash"].ToString(), out decimal? cash))
        {
            return (null, OperationsDeliveryErrors.CashInvalid);
        }


        return (new RecordOperationsDeliveryStopRequest
        {
            RouteId = routeId,
            StopId = stopId,
            Delivered = form["outcome"].ToString() == "delivered",
            ReceiverName = form["receiver"].ToString(),
            IdKind = Enum.TryParse(form["idKind"].ToString(), false, out OperationsPickupIdKind idKind) && Enum.IsDefined(idKind) ? idKind : null,
            IdLast = form["idLast"].ToString(),
            Signature = signature is { Length: > 0 } ? signature : signature is null ? null : new byte[] { 0 },
            Photo = photo,
            Code = form["code"].ToString(),
            Cash = cash,
            Failure = form["failure"].ToString(),
            Note = form["note"].ToString(),
            PortalSlug = OperationsStaffResults.PortalSlug(http),
            HappenedUtc = DateTimeOffset.TryParse(form["happenedUtc"].ToString(), System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.AssumeUniversal, out DateTimeOffset happened) ? happened : null,
            Queued = form["queued"].ToString() == "1"
        }, null);
    }

    // Door pickup step 3: a pickup stop comes to the same address (so the phone keeps it offline like a delivery); its outcome says which it is.
    private static async Task<Error?> RecordAnyAsync(HttpContext http, RecordOperationsDeliveryStopRequest request, RecordOperationsDeliveryStopUseCase record,
        Vixly.Operations.Application.UseCases.Delivery.RecordOperationsPickupStop.RecordOperationsPickupStopUseCase pickup)
    {
        IFormCollection form = await http.Request.ReadFormAsync(http.RequestAborted);
        string outcome = form["outcome"].ToString();

        if (outcome is "picked_up" or "missed")
        {
            return (await pickup.ExecuteAsync(OperationsCurrentUser.Context(http), new Vixly.Operations.Application.UseCases.Delivery.RecordOperationsPickupStop.RecordOperationsPickupStopRequest
            {
                RouteId = request.RouteId,
                StopId = request.StopId,
                PickedUp = outcome == "picked_up",
                SenderName = form["sender"].ToString(),
                Pieces = int.TryParse(form["pieces"].ToString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int pieces) ? pieces : 0,
                Signature = request.Signature,
                Photo = request.Photo,
                Reason = form["miss"].ToString(),
                Note = request.Note,
                PortalSlug = request.PortalSlug,
                NotPaid = form["notPaid"].ToString() == "true"
            }, http.RequestAborted)).Error;
        }

        return (await record.ExecuteAsync(OperationsCurrentUser.Context(http), request, http.RequestAborted)).Error;
    }

    private static async Task<IResult> RouteAsync(HttpContext http, Guid routeId, Error? error, string? info, GetOperationsDeliveryRouteUseCase get, GetOperationsSignInBrandUseCase brand,
        OperationsErrorText errors)
    {
        GetOperationsDeliveryRouteResponse response = await get.ExecuteAsync(OperationsCurrentUser.Context(http), new GetOperationsDeliveryRouteRequest { RouteId = routeId }, http.RequestAborted);

        if (!response.Succeeded && error is null)
        {
            return Results.NotFound();
        }

        // Slice 12C: the route page may read the phone's position (only the driver's page sends it, while the route is out).
        http.Items[Vixly.Shared.Hosting.VixlySecurityHeaders.PermissionsPolicyItem] = "camera=(), microphone=(), geolocation=(self), payment=()";
        Vixly.Operations.Infrastructure.Maps.OperationsMapTiles tiles = http.RequestServices.GetRequiredService<Vixly.Operations.Infrastructure.Maps.OperationsMapTiles>();

        return OperationsStaffResults.Page<DeliveryRoutePage>(http, new
        {
            MapAttribution = tiles.Enabled ? tiles.Attribution : null,
            Company = await OperationsStaffResults.CompanyAsync(http, brand),
            RouteId = routeId,
            response.Number,
            response.Status,
            response.ServiceDate,
            response.DriverName,
            response.WarehouseName,
            response.TimeZone,
            response.Planner,
            response.CanRecord,
            response.Stops,
            response.Waiting,
            response.Pickups,
            response.CashCollected,
            response.CashHandedIn,
            response.SettleNote,
            response.CancelReason,
            response.CashPaidIn,
            response.Proofs,
            response.Recording,
            response.CashOnDelivery,
            response.CurrencyCode,
            Error = errors.Describe(error ?? response.Error),
            Info = info
        });
    }

    private static async Task<IResult> PlaceAsync(HttpContext http, Guid routeId, Guid stopId, Error? error, decimal? latitude, decimal? longitude,
        GetOperationsDeliveryRouteUseCase get, GetOperationsSignInBrandUseCase brand, OperationsErrorText errors)
    {
        GetOperationsDeliveryRouteResponse response = await get.ExecuteAsync(OperationsCurrentUser.Context(http), new GetOperationsDeliveryRouteRequest { RouteId = routeId }, http.RequestAborted);

        // Hidden as well as refused: the planner until the route is settled, or its driver while it is out (the use case checks again).
        if (!response.Succeeded || response.Stops.FirstOrDefault(item => item.Id == stopId) is not { } stop || stop.Status != OperationsStopStatus.Pending
            || !(response.Planner ? response.Status is not (OperationsRouteStatus.Settled or OperationsRouteStatus.Cancelled) : response.Status == OperationsRouteStatus.Out))
        {
            return Results.NotFound();
        }

        // The driver's phone may give its own place at the door.
        http.Items[Vixly.Shared.Hosting.VixlySecurityHeaders.PermissionsPolicyItem] = "camera=(), microphone=(), geolocation=(self), payment=()";
        Vixly.Operations.Infrastructure.Maps.OperationsMapTiles tiles = http.RequestServices.GetRequiredService<Vixly.Operations.Infrastructure.Maps.OperationsMapTiles>();

        return OperationsStaffResults.Page<DeliveryStopPlacePage>(http, new
        {
            Company = await OperationsStaffResults.CompanyAsync(http, brand),
            MapAttribution = tiles.Enabled ? tiles.Attribution : null,
            RouteId = routeId,
            StopId = stopId,
            stop.Number,
            stop.AddressLine,
            Latitude = latitude ?? stop.Latitude,
            Longitude = longitude ?? stop.Longitude,
            response.Planner,
            Error = errors.Describe(error)
        });
    }

    private static async Task<IResult> SettingsAsync(HttpContext http, Error? error, string? info, GetOperationsDeliverySettingsUseCase get, GetOperationsSignInBrandUseCase brand,
        OperationsErrorText errors)
    {
        GetOperationsDeliverySettingsResponse response = await get.ExecuteAsync(OperationsCurrentUser.Context(http), new GetOperationsDeliverySettingsRequest(), http.RequestAborted);
        return OperationsStaffResults.Page<DeliverySettingsPage>(http, new
        {
            Company = await OperationsStaffResults.CompanyAsync(http, brand),
            response.Recording,
            response.CashOnDelivery,
            response.Tries,
            response.AfterFailed,
            response.Proofs,
            response.Emails,
            response.CanEdit,
            response.Nearby,
            response.NearbyMinutes,
            response.NearbyChannel,
            Error = errors.Describe(error ?? response.Error),
            Info = info
        });
    }
}
