using UnityEngine;

public class PlayerController : MonoBehaviour {

    [SerializeField] private ParticleSystem enemyEffect;
    private Animator anim;
    private SphereCollider attackCollider; // 当たり判定
    private float attackTime = 0.0f; // 攻撃の時間

    void Start() {
        anim = GetComponent<Animator>();
        attackCollider = GetComponent<SphereCollider>();
    }

    void Update() {
        float x = Input.GetAxis("Horizontal"); // Horizontal→左右
        float z = Input.GetAxis("Vertical"); // Vertical→上下
        if (x != 0 || z != 0) { // isRun→trueで走る
            anim.SetBool("isRun", true); 
            transform.position += new Vector3(x, 0, z) * Time.deltaTime * 5.0f; // フレームレートによって移動速度かわらないようにする、移動速度5.0f
        } else {
            anim.SetBool("isRun", false);
        }

        if (Input.GetKeyDown(KeyCode.Space)) { // Spaceキーを押したら
            anim.SetTrigger("DoAttack"); // 攻撃アニメーションを再生する
            attackCollider.enabled = true; // 攻撃の当たり判定を有効にする
        }

        if (attackCollider.enabled) { // 攻撃の当たり判定があったら
            attackTime += Time.deltaTime;
            if (attackTime > 0.5f) { // 攻撃の当たり判定を0.5秒で消す
                attackCollider.enabled = false;
                attackTime = 0.0f;
            }
        }
    }

    private void OnTriggerStay(Collider other) {
        if (other.tag == "Enemy") { //　当たり判定を出した対象にEnemyタグがついていたら
            Destroy(other.gameObject); // オブジェクトを消す
            Instantiate(enemyEffect, other.transform.position, Quaternion.identity); 
        }
    }
}
