# Notiflex 0.6.1 method amendment

This amendment updates the [0.6.0 method](CURRENT-METHOD-0.6.0.md). Normalized interruption, occlusion and social costs, urgency weights, explicit referents and the separate delivery stage retain their existing definitions.

## Qualified interaction support

Person eligibility, screen exclusion, multi-person ambiguity and recent-speech requirements are unchanged. Let `v` be the clamped confidence/angle/incumbency score of the eligible person and `a` be acoustic support: 0.72 for recent speech or 0.95 for qualifying anonymous turn evidence. Interaction support is now `min(v, a)`. This is a fuzzy conjunction of engineering scores, not multiplication of independent probabilities. The 0.55 Conversation proposal threshold and temporal context support remain in force. Silence or speech without an eligible person cannot establish Conversation.

## Depth-fitted view candidates

The four original view positions remain candidates. Each also supplies a direction for an optional nearer position. Five environment-depth rays sample the center and corners of the reference card envelope. Depth fitting requires a valid center and at least three valid samples, with hit distances in [0.2, 8] m.

For ray `j`, let `h_j` be its hit distance and `q_j` the reference corner-to-head distance divided by reference center-to-head distance. The permitted center distance is `min(referenceDistance, min_j((h_j - 0.18) / q_j))` over valid samples. It must remain at least 0.8 m. Fitting never clamps a too-close obstruction into a supposedly valid reading distance. A fitted candidate is added only when at least 0.08 m nearer than its reference position.

The fitted distance contracts immediately when a nearer obstacle is measured and expands at most 0.15 m/s. A sampling gap over 0.5 s resets the filter. Candidate scale is `distance / 1.8`, including distances below 1.8 m, so the projected angular envelope matches the original reference card. Both geometry evaluation and rendering use that same scale.

Every fitted candidate passes the existing full-card person protection, mapped collision prism, viewport/stereo margins, depth, incidence, reading-distance and urgency constraints. The fit is candidate generation, not an exemption from these constraints. Missing depth does not generate a fitted candidate. Plane candidates now stand 0.15 m in front of the mapped plane rather than 0.08 m.

## Temporal visual eligibility

In automatic camera mode, a candidate must remain geometrically eligible for at least 0.35 s before being selected. The state is tracked separately by candidate ID. A failed constraint rejects immediately and resets its clear interval; a missing candidate or evaluation gap over 0.25 s also resets it. New requests, environment changes and automatic-mode changes reset these intervals. A blocked incumbent may immediately yield to an already qualified alternative; it is never held visible through a detected person or obstacle.

When a geometrically eligible candidate is still settling and context is not Physical, delivery is Deferred during this short interval rather than generating fallback audio. Physical delivery retains its existing audio/person/speech checks. Explicit reading retains a still-eligible incumbent instead of forcing a jump, while still reevaluating its full-card geometry. All original switch-cost and channel rules apply after eligibility.

## Observable diagnostics

Candidates report `presentationScale`, `geometricallyEligible` and `stableFor`; temporary withholding reports `placement_settling`. Fitted candidates identify their source as `depth_fitted_head_relative`. `placementEvaluationMs` measures context/candidate generation, geometric evaluation and selection on the current tick, excluding log serialization and rendering. These timings do not substitute for whole-frame or sustained-performance measurements.
