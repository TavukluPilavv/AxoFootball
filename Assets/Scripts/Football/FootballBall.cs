using UnityEngine;
namespace AxoFootball {
 [RequireComponent(typeof(Rigidbody))]
 public class FootballBall : MonoBehaviour {
  [SerializeField] private float groundPassForce=8f,loftPassForce=9f,throughPassForce=10f,shotForce=15f,shotLift=0.12f;
  [SerializeField,Range(0f,1f)] private float momentumRetentionOnKick=0.25f;
  private Rigidbody body; public Rigidbody Body=>body;
  private void Awake(){body=GetComponent<Rigidbody>();body.maxAngularVelocity=30f;}
  public void Kick(Vector3 direction,float force,float lift=0f)=>Kick(direction,force,1f,lift);
  public void Kick(Vector3 direction,float force,float power01,float lift=0f){
   if(direction.sqrMagnitude<0.001f)return;body.isKinematic=false;body.velocity*=momentumRetentionOnKick;
   Vector3 launch=(direction.normalized+Vector3.up*lift).normalized;body.AddForce(launch*force*Mathf.Clamp01(power01),ForceMode.Impulse);
  }
  public void GroundPass(Vector3 d)=>GroundPass(d,1f); public void GroundPass(Vector3 d,float p)=>Kick(d,groundPassForce,p);
  public void LoftedPass(Vector3 d)=>LoftedPass(d,1f); public void LoftedPass(Vector3 d,float p)=>Kick(d,loftPassForce,p,0.32f);
  public void ThroughPass(Vector3 d)=>ThroughPass(d,1f); public void ThroughPass(Vector3 d,float p)=>Kick(d,throughPassForce,p,0.08f);
  public void Shoot(Vector3 d)=>Shoot(d,1f); public void Shoot(Vector3 d,float p)=>Kick(d,shotForce,p,shotLift);
 }}