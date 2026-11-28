# Quest 3S stability retest, 0.6.1

Install `NotiflexVR-0.6.1.apk` as an upgrade (`adb install -r`). The package remains `org.notiflex.prototype`, version code 7. Existing grants and data are retained; no new permissions are introduced by this update.

```sh
adb shell am force-stop org.notiflex.prototype
adb shell am start -a android.intent.action.MAIN -c android.intent.category.LAUNCHER \
  -n org.notiflex.prototype/com.unity3d.player.UnityPlayerGameActivity \
  --ez notiflex_test_notifications true --ez notiflex_local_speech true
```

Select the correct device with `adb -s SERIAL` when needed. Scheduled development messages run every 15 seconds for three minutes. Restart to begin another interval. Complete any system boundary dialog normally.

## Conversation and visibility

1. Face the helper with both controllers down. Stay quiet together for 10 seconds.
2. Alternate speaking for approximately five seconds each for 40 seconds, keeping the helper in view. Do not point/pinch at or explicitly read notifications during this part.
3. Report whether a small cue remains visible, appears/disappears rapidly, or stays hidden. Report any chime separately.
4. Compare diagnostics with the preceding 0.6.0 trial: qualified speech/person proposals must now enter settled Conversation, with normal-priority Peripheral delivery when an eligible placement exists. A fully blocked view may correctly remain Deferred. No audible notification is expected while the person is detected.

Inspect fitted-candidate source, geometric eligibility, `placement_settling`, `stableFor`, final rejection reasons and decision transitions. Distinguish legitimate deferral when geometry/persons block all positions from repeated flashes under a stable clear view. Anonymous two-speaker separation is a separate check; speech plus an eligible person does not require successful diarization.

## Regression checks

| Trial | Required observation |
|---|---|
| Nearby wall/furniture | A fitted candidate appears only where full-card depth/map/person constraints allow it. Inspect distance and `presentationScale`; moving closer cannot violate the 0.8 m minimum. |
| Interposed person/obstacle | An invalid incumbent hides immediately or yields to an already qualified alternative. The clear-interval gate never keeps a blocked cue visible. |
| Bare-hand reading | A released, targeted pinch expands a stable cue at its still-eligible position. Further pinches paginate/dismiss as before. |
| Desk | Fresh work-object evidence settles Focus; a normal request becomes Visual without a `read_requested` event. |
| Physical | With the helper out of view, quietly fold material with both hands for 30–45 seconds. Require `audio_play_requested` during settled Physical, and count at most one chime per request. A sound heard before Physical settles does not pass the causal check. |

Record on-headset `placementEvaluationMs` alongside whole-frame/camera/audio freshness. A fast software test or isolated evaluator timing cannot pass sustained frame-rate acceptance. Broader referent, negative, multi-room and thermal trials remain in the [0.6.0 checklist](QUEST-ACCEPTANCE-0.6.0.md).

Save raw diagnostic logs locally with study access controls. Public evidence should contain only aggregate counts, results and operator observations without room IDs, positions or acoustic identifiers.
