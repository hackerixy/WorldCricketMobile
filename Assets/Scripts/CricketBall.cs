using UnityEngine;
namespace WorldCricket {
 [RequireComponent(typeof(Rigidbody), typeof(SphereCollider))]
 public class CricketBall : MonoBehaviour {
  Rigidbody body; bool delivered;
  public System.Action<int> OnBoundary;
  void Awake() { body = GetComponent<Rigidbody>(); GetComponent<SphereCollider>().radius = .5f; body.mass = .16f; body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic; }
  public void Bowl(Vector3 origin, Vector3 velocity) { transform.position = origin; body.velocity = Vector3.zero; body.angularVelocity = Vector3.zero; delivered = true; body.isKinematic = false; body.AddForce(velocity, ForceMode.VelocityChange); }
  public void Hit(Vector3 direction, float power) { if (!delivered) return; body.velocity = Vector3.zero; body.AddForce(direction.normalized * power + Vector3.up * power * .22f, ForceMode.VelocityChange); delivered = false; }
  void OnCollisionEnter(Collision c) { if (c.collider.CompareTag("Boundary")) { OnBoundary?.Invoke(body.velocity.magnitude > 8 ? 6 : 4); delivered = false; } }
 }
}
