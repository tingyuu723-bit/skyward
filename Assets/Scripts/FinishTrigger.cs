using UnityEngine;
using UnityEngine.SceneManagement;

public class FinishTrigger : MonoBehaviour
{
    private bool isFinished = false;

    private void OnTriggerStay(Collider other)
    {
        if (isFinished) return;

        BirdController bird =
            other.GetComponentInParent<BirdController>();

        if (bird == null) return;

        Rigidbody rb = bird.GetComponent<Rigidbody>();

        if (rb == null) return;

        // 確認鳥的垂直速度接近停止
        if (Mathf.Abs(rb.velocity.y) < 0.1f)
        {
            isFinished = true;
            SceneManager.LoadScene("Result");
        }
    }
}