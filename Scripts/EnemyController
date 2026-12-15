using UnityEngine;

public class EnemyController : MonoBehaviour{
    private GameObject player;
    
    void Start() {
        player = GameObject.Find("Player"); // プレイヤーの位置を探す
    }

    
    void Update() {
        transform.position = Vector3.MoveTowards(
            transform.position, //　現在の敵の位置
            player.transform.position, //　プレイヤーの位置
            Time.deltaTime * 2.0f //　移動速度
        );
    }
}
