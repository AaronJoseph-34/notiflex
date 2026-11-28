# Quest 3S trials, 27 November 2026

These are bounded operator observations and application diagnostics from version 0.6.0, not a controlled user study. Raw spatial/interaction logs are retained locally outside this public repository.

| Check | Observed result |
|---|---|
| Startup and permissions | Operator saw the real room in passthrough. Saved-room geometry loaded, live depth returned hits and the local speech model executed. Camera, microphone and spatial permissions were granted. |
| Desk | Focus was inferred and a mapped-plane candidate won. The operator saw a full message, but a preceding explicit read event prevents attributing that expansion solely to automatic Focus delivery. |
| Bare-hand reading | With controllers set down, the operator reported that pointing highlighted a cue and pinching opened it. Two hands and explicit read/Visual events were observed. |
| Physical task | The operator heard a chime while folding material. Diagnostics recorded sustained bare-hand manipulation and settled Physical context, but sound events occurred before that settled state. Context-to-audio causality remains inconclusive in this trial. |
| Audio repetition | Sound played at most once per request in the inspected physical-task session. |
| Conversation | The operator reported that a cue appeared and disappeared. Speech and a depth-grounded person were observed, but Conversation never settled. Frequent depth rejections alternated with eligible peripheral placement. |
| Anonymous acoustic evidence | The speaker model ran on the headset; the inspected conversation trial reached one anonymous speaker and zero switches. Two-speaker separation was not demonstrated. |

## Findings motivating 0.6.1

The conversation session's maximum interaction support was approximately 0.535, below the 0.55 threshold. Multiplying the qualified visual score by the acoustic support weakened otherwise sufficient evidence. Version 0.6.1 uses their minimum as a fuzzy conjunction, retaining all existing qualification thresholds, ambiguity exclusions and context dwell.

Fixed view positions could fall behind nearby room geometry. Their immediate eligibility toggled with depth samples, causing visible Peripheral/Deferred alternation. Version 0.6.1 adds depth-fitted view candidates and delayed visual eligibility; invalid geometry still hides a notification immediately. See [the method amendment](METHOD-AMENDMENT-0.6.1.md).

These observations do not pass multi-room recovery, persistent referent association, two-speaker diarization, sustained frame rate, arbitrary activity recognition or human interruption/engagement outcomes. The [0.6.0 acceptance procedure](QUEST-ACCEPTANCE-0.6.0.md) remains the broader test checklist.
