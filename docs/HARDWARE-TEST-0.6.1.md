# Quest 3S stability trial, 27 November 2026

Version 0.6.1/code 7 was installed as a signed upgrade and launched on the same Quest 3S. The operator confirmed real-room passthrough and reported: **“Small cues stay steady; no chime.”** A further centered-person repeat was canceled by the operator. The test application was then stopped, ending its scheduled notifications and sensor processing; the installed build remains available.

## Evidence from the completed retest

- Seventy-one fresh camera-observation events were captured. Mapped-plane placements were selected in 57 observations, depth-fitted head-relative placements in five, and original head-relative placements in four. The remaining observations had no selected position.
- No audio-play request or explicit read request occurred in the inspected session, consistent with the operator's silent small-cue observation.
- Conversation was proposed in two observations but never became the settled context. The user-visible cue result therefore does **not** establish successful conversation classification; Unknown can also choose Peripheral delivery.
- The local speaker model executed, with one anonymous speaker and zero switches observed. This does not pass two-speaker separation.
- Placement evaluation at camera-observation events had median approximately 3.47 ms and maximum 4.45 ms. This measures the instrumented evaluator segment, not full frames, sustained headset frame rate or end-to-end latency.

The operator's steady-cue report is a bounded visual result from one session, not a general no-flicker guarantee. Nearby-depth fitting and temporal constraints are covered by the passing software regression suite; sustained performance, broader geometric reliability and context recognition remain separate acceptance checks.

Raw logs remain local outside this public repository. Public [aggregate evidence](../evidence/stability-0.6.1/hardware-aggregate.json) contains no room IDs, coordinates, waveforms or embeddings. See the [method amendment](METHOD-AMENDMENT-0.6.1.md) and [retest procedure](QUEST-ACCEPTANCE-0.6.1.md).
