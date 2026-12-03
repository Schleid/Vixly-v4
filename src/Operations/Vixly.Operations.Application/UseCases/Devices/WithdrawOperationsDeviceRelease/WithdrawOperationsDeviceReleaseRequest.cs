namespace Vixly.Operations.Application.UseCases.Devices.WithdrawOperationsDeviceRelease;

// =========================================================
// FILE: WithdrawOperationsDeviceReleaseRequest.cs
//
// PURPOSE:
// The company takes back a licence release it asked for, before Control decides (owner, 2026-11-19, P-6).
//
// RESPONSIBILITIES:
// - Carry the second-factor code and the device
//
// IMPORTANT NOTES:
// - Same permission as asking for the release; Platform checks the device is still waiting
// =========================================================
public sealed class WithdrawOperationsDeviceReleaseRequest
{
    public Guid DeviceId { get; init; }

    public string Code { get; init; } = string.Empty;
}
