using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace Notiflex.VR.Editor
{
    public sealed class PlacementStabilityTests
    {
        static PlacementResult Choice(string id,bool allowed=true)=>new PlacementResult {id=id,eligible=allowed,rejected=allowed?"":"live_depth_occlusion",total=id=="A"?.1f:.2f};
        [Test] public void TemporalGateRejectsFastFlashesAndKeepsStableAlternatives()
        {
            var gate=new TemporalPlacementGate();List<PlacementResult> rows=null;
            for(int i=0;i<=4;i++)
            {
                rows=new List<PlacementResult>{Choice("A"),Choice("B")};gate.Apply(rows,i*.1f);
                Assert.AreEqual(i>=4,rows[0].eligible);Assert.IsTrue(rows[0].geometricallyEligible);
            }
            rows=new List<PlacementResult>{Choice("A",false),Choice("B")};gate.Apply(rows,.5f);
            Assert.IsFalse(rows[0].eligible);Assert.AreEqual("live_depth_occlusion",rows[0].rejected);
            Assert.AreEqual("B",PlacementPolicy.Best(rows).id,"A blocked incumbent must yield immediately to a stable clear alternative");
            for(int i=6;i<=12;i++)
            {
                rows=new List<PlacementResult>{Choice("A",i%2==0),Choice("B")};gate.Apply(rows,i*.1f);
                Assert.IsFalse(rows[0].eligible,"One clear depth sample cannot flash the card");Assert.IsTrue(rows[1].eligible);
            }
            rows=new List<PlacementResult>{Choice("B")};gate.Apply(rows,2);Assert.IsFalse(rows[0].eligible,"A tracking/scheduling gap requires a new clear interval");
            gate.Reset();rows=new List<PlacementResult>{Choice("B")};gate.Apply(rows,2.1f);Assert.IsFalse(rows[0].eligible);
            rows=new List<PlacementResult>{Choice("B")};gate.Apply(rows,float.NaN);Assert.IsFalse(rows[0].eligible);
        }
        [Test] public void RadialFitHonorsClearanceMinimumDistanceAndMissingDepth()
        {
            var ratios=new[]{1f,1.1f,1.1f,1.1f,1.1f};var hits=new[]{1.4f,1.54f,1.54f,1.54f,1.54f};
            Assert.IsTrue(DepthAwareViewCandidates.TryDistance(1.8f,hits,ratios,out float distance));
            for(int i=0;i<hits.Length;i++)Assert.LessOrEqual(distance*ratios[i],hits[i]-.18f+1e-5f);
            hits[0]=float.NaN;Assert.IsFalse(DepthAwareViewCandidates.TryDistance(1.8f,hits,ratios,out _));
            Assert.IsFalse(DepthAwareViewCandidates.TryDistance(1.8f,new[]{.7f,.7f,.7f,.7f,.7f},ratios,out _),"An obstruction too near the head must not be solved by violating reading distance");
            Assert.IsFalse(DepthAwareViewCandidates.TryDistance(1.8f,new[]{1f,1f,float.NaN,float.NaN,float.NaN},ratios,out _));
            var filter=new InwardDistanceFilter();Assert.AreEqual(1.4f,filter.Update(1.4f,0),1e-5f);
            Assert.AreEqual(.9f,filter.Update(.9f,.1f),1e-5f,"A nearer obstacle pulls the candidate inward immediately");
            Assert.AreEqual(.915f,filter.Update(1.5f,.2f),1e-5f,"Outward release is limited to 0.15 m/s");
            Assert.AreEqual(.8f,filter.Update(.8f,.3f),1e-5f);Assert.AreEqual(0,filter.Update(float.NaN,.4f));
        }
        [Test] public void DepthFittedEnvelopeStaysInFrontOfWallsAndProtectsPeople()
        {
            var go=new GameObject("Depth fitting head");GameObject wall=null;
            try
            {
                var camera=go.AddComponent<Camera>();camera.fieldOfView=90;camera.aspect=1.6f;
                var fitter=new DepthAwareViewCandidates();var candidates=new List<PlacementCandidate>();
                bool Sample(Ray ray,float max,out Vector3 point)
                {float distance=(1.2f-ray.origin.z)/ray.direction.z;point=ray.GetPoint(distance);return distance>.15f&&distance<=max;}
                fitter.Add(camera,new Vector2(.62f,.29f),candidates,0,Sample);Assert.AreEqual(4,candidates.Count);
                wall=GameObject.CreatePrimitive(PrimitiveType.Cube);wall.transform.position=Vector3.forward*1.2f;wall.transform.localScale=new Vector3(8,8,.02f);Physics.SyncTransforms();
                var context=new ContextSnapshot {poseValid=true,age=0,activity=Activity.Unknown,workload=.1f,audioEnabled=true};var evaluator=new SpatialEvaluator();
                evaluator.Evaluate(camera,null,null,null,context,Priority.Normal,10,null,null,candidates);
                Assert.IsTrue(evaluator.Results.Find(r=>r.id=="Depth fitted view center").eligible);
                Assert.IsFalse(evaluator.Results.Find(r=>r.id=="View center").eligible,"The original 1.8 m card is behind the 1.2 m wall");
                foreach(var c in candidates)
                {
                    Assert.GreaterOrEqual(c.position.magnitude,.8f);Assert.Less(c.position.z,1.2f-.1f);
                    Assert.AreEqual(c.position.magnitude/1.8f,c.presentationScale,1e-5f);
                }
                var protectedPerson=new List<ViewportRegion>{new ViewportRegion {kind=RegionKind.Face,rect=new Rect(0,0,1,1)}};
                evaluator.Evaluate(camera,null,null,null,context,Priority.Normal,10,protectedPerson,null,candidates);
                Assert.IsNull(PlacementPolicy.Best(evaluator.Results),"Depth fitting never bypasses person protection");
                UnityEngine.Object.DestroyImmediate(wall);wall=null;
                var center=candidates[0];
                Vector3[] Corners(Vector3 p,float scale)=>new[]{p+new Vector3(-.31f,-.145f,0)*scale,p+new Vector3(-.31f,.145f,0)*scale,p+new Vector3(.31f,-.145f,0)*scale,p+new Vector3(.31f,.145f,0)*scale};
                Assert.IsTrue(SpatialEvaluator.Project(camera,Corners(Vector3.forward*1.8f,1),out var original));
                Assert.IsTrue(SpatialEvaluator.Project(camera,Corners(center.position,center.presentationScale),out var fitted));
                Assert.AreEqual(original.width,fitted.width,1e-5f);Assert.AreEqual(original.height,fitted.height,1e-5f,"Rendering and scoring preserve the original angular text envelope");
            }
            finally{if(wall!=null)UnityEngine.Object.DestroyImmediate(wall);UnityEngine.Object.DestroyImmediate(go);}
        }
        [Test] public void QualifiedSpeechAndPersonCuesDoNotRequireMultipliedProbabilities()
        {
            var detection=new CameraDetection {classId=0,score=.74f,direction=Vector3.forward,viewport=new Rect(.25f,.2f,.5f,.6f)};
            var tracker=new SpatialObjectTracker();var observation=new GroundedObservation {detection=detection,metric=true,position=Vector3.forward*2,variance=.001f};
            tracker.Update(new[]{observation},0);tracker.Update(new[]{observation},.2f);
            var visual=new AutomaticEstimate {proposed=Activity.Conversation};var speech=new SpeechEvidence {available=true,lastSpeechTime=.2f,recentSpeechRatio=.4f};
            var fusion=new MultimodalContextEstimator();var result=fusion.Fuse(visual,new[]{detection},tracker.Tracks,default,speech,Vector3.zero,Vector3.forward,0,.2f);
            Assert.AreEqual(Activity.Conversation,result.proposed,"0.74 person evidence plus qualified speech previously multiplied below 0.55");
            Assert.AreEqual(.72f,result.interactionSupport,1e-5f);
            Assert.AreEqual(Activity.Unknown,new MultimodalContextEstimator().Fuse(visual,new[]{detection},tracker.Tracks,default,default,Vector3.zero,Vector3.forward,0,.2f).proposed,"Silence cannot establish a conversation");
            tracker.Tracks[0].confidence=.51f;
            Assert.AreEqual(Activity.Unknown,new MultimodalContextEstimator().Fuse(visual,new[]{detection},tracker.Tracks,default,speech,Vector3.zero,Vector3.forward,0,.2f).proposed,"Weak person evidence is still insufficient");
        }
    }
}
