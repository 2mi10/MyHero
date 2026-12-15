using UnityEngine;

public class EnemySpawn : MonoBehaviour {
    [SerializeField] private GameObject enemyPrefab; // Inspectorから敵のPrefabを設定できるようにする

    private GameObject player; //　プレイヤーの位置を探す
    private Vector3 enemySpawnPoint; // 敵のスポーン位置を保存する
    private float spawnTime = 3.0f; //　敵を出す時間

    
    void Start() { //　最初の敵を出す
        player = GameObject.Find("Player");
        enemySpawnPoint = new Vector3( // 敵の出る位置を決める
            player.transform.position.x + Random.Range(-10.0f, 10.0f), // プレイヤーのx座標からランダムに-10から10の範囲で出す
            player.transform.position.y, // プレイヤーと同じ高さに出す
            player.transform.position.z + Random.Range(-10.0f, 15.0f) // プレイヤーのz座標からランダムに-10から15の範囲で出す
        );
        Instantiate(enemyPrefab, enemySpawnPoint, new Quaternion(0,180,0,0)); // Prefabなどから新しいオブジェクトを作る
    } // Quaternion=敵の向き

    
    void Update() {
        if (Time.time > spawnTime) { //　Time.time=ゲームが始まってからの時間
            enemySpawnPoint = new Vector3( // 新しい敵の出る位置
            player.transform.position.x + Random.Range(-10.0f, 10.0f),
            player.transform.position.y,
            player.transform.position.z + Random.Range(-10.0f, 15.0f)
           );
           Instantiate(enemyPrefab, enemySpawnPoint, new Quaternion(0,180,0,0));
           spawnTime = Time.time + Random.Range(1.0f, 3.0f); // 次の敵が出る時間を決める（1～3秒）
        }
    }
}
