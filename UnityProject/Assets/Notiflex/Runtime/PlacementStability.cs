using System.Collections.Generic;
using UnityEngine;

namespace Notiflex.VR
{
    public delegate bool PlacementDepthSampler(Ray ray,float maximumDistance,out Vector3 point);

    // Keep the original angular envelope while pulling a view-relative candidate
    // in front of observed geometry. Final person/map/depth gates still apply.
    public sealed class DepthAwareViewCandidates
    {
        readonly InwardDistanceFilter[] radii={new InwardDistanceFilter(),new InwardDistanceFilter(),new InwardDistanceFilter(),new InwardDistanceFilter()};
        static readonly Vector3[] offsets={new Vector3(0,0,1.8f),new Vector3(-.85f,.08f,1.8f),new Vector3(.85f,.08f,1.8f),new Vector3(0,.55f,1.8f)};
        static readonly string[] names={"center","left","right","upper"};
        public void Reset(){foreach(var radius in radii)radius.Reset();}
        public void Add(Camera camera,Vector2 panelSize,List<PlacementCandidate> output,float now,PlacementDepthSampler sample)
        {
            var head=camera.transform;
            for(int i=0;i<offsets.Length;i++)
            {
                float referenceDistance=offsets[i].magnitude;
                Vector3 center=head.TransformPoint(offsets[i]);
                float scale=referenceDistance/1.8f;
                Vector3 right=head.right*panelSize.x*scale/2,up=head.up*panelSize.y*scale/2;
                var targets=new[]{center,center-right-up,center-right+up,center+right-up,center+right+up};
                var distances=new float[5];var ratios=new float[5];
                for(int j=0;j<targets.Length;j++)
                {
                    Vector3 delta=targets[j]-head.position;ratios[j]=delta.magnitude/referenceDistance;
                    if(sample(new Ray(head.position,delta.normalized),PlacementPolicy.MaxDistance*ratios[j]+.25f,out var point))
                        distances[j]=Vector3.Dot(point-head.position,delta.normalized);
                    else distances[j]=float.NaN;
                }
                if(!TryDistance(referenceDistance,distances,ratios,out float safeDistance))continue;
                float distance=radii[i].Update(safeDistance,now);
                if(distance<PlacementPolicy.MinDistance||referenceDistance-distance<.08f)continue;
                output.Add(new PlacementCandidate {id="Depth fitted view "+names[i],source="depth_fitted_head_relative",
                    position=head.position+(center-head.position).normalized*distance,rotation=head.rotation,presentationScale=distance/1.8f});
            }
        }
        public static bool TryDistance(float referenceDistance,float[] hits,float[] ratios,out float distance)
        {
            distance=referenceDistance;
            if(!PlacementPolicy.Finite(referenceDistance)||referenceDistance<PlacementPolicy.MinDistance||hits==null||ratios==null||hits.Length!=5||ratios.Length!=5)return false;
            int count=0;
            for(int i=0;i<5;i++)
            {
                bool valid=PlacementPolicy.Finite(hits[i])&&hits[i]>=.2f&&hits[i]<=8&&PlacementPolicy.Finite(ratios[i])&&ratios[i]>.5f;
                if(i==0&&!valid)return false;
                if(!valid)continue;
                count++;distance=Mathf.Min(distance,(hits[i]-.18f)/ratios[i]);
            }
            return count>=3&&distance>=PlacementPolicy.MinDistance;
        }
    }

    public sealed class InwardDistanceFilter
    {
        bool initialized;float value,last;
        public void Reset(){initialized=false;}
        public float Update(float maximum,float now)
        {
            if(!PlacementPolicy.Finite(maximum)||!PlacementPolicy.Finite(now)){Reset();return 0;}
            float dt=now-last;
            if(!initialized||dt<0||dt>.5f){value=maximum;initialized=true;}
            else value=Mathf.Min(maximum,value+.15f*dt); // Tighten immediately, release outward slowly.
            last=now;return value;
        }
    }

    // Fast rejection, delayed eligibility: an invalid placement is never kept
    // visible, while a one-frame clear result cannot repeatedly flash a card.
    public sealed class TemporalPlacementGate
    {
        sealed class State {public float since,last;}
        readonly Dictionary<string,State> states=new Dictionary<string,State>();
        public bool HasGeometricCandidate {get;private set;}
        public void Reset(){states.Clear();HasGeometricCandidate=false;}
        public void Apply(IList<PlacementResult> results,float now)
        {
            HasGeometricCandidate=false;var seen=new HashSet<string>();
            foreach(var r in results)
            {
                r.geometricallyEligible=r.eligible;r.stableFor=0;
                if(!PlacementPolicy.Finite(now)||string.IsNullOrEmpty(r.id)){PlacementPolicy.Reject(r,"invalid_stability_input");if(r.id!=null)states.Remove(r.id);continue;}
                if(!r.eligible){states.Remove(r.id);continue;}
                HasGeometricCandidate=true;seen.Add(r.id);
                if(!states.TryGetValue(r.id,out var state)||now<state.last||now-state.last>.25f)
                {state=new State {since=now,last=now};states[r.id]=state;}
                state.last=now;r.stableFor=now-state.since;
                if(r.stableFor<.35f)PlacementPolicy.Reject(r,"placement_settling");
            }
            foreach(string id in new List<string>(states.Keys))if(!seen.Contains(id))states.Remove(id);
        }
    }
}
