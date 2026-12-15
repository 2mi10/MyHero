using UnityEngine;
using UnityEngine.UI;

public class EnemyHealth : MonoBehaviour {
    [SerializeField] private int maxHP = 30;
    [SerializeField] private GameObject deathEffectPrefab;
    [SerializeField] private Slider hpSlider;

    private int currentHP;
    private bool isDead = false;

    void Start() {
        
        currentHP = maxHP;

        
        if (hpSlider != null) {
            hpSlider.maxValue = maxHP;
            hpSlider.value = currentHP;
        }
    }

    
    public void TakeDamage(int damage) {
       
        if (isDead) {
            return;
        }

       
        if (damage <= 0) {
            return;
        }

        // HPを減らす
        currentHP -= damage;

        
        currentHP = Mathf.Max(currentHP, 0);

        
        if (hpSlider != null) {
            hpSlider.value = currentHP;
        }

        
        if (currentHP <= 0) {
            Die();
        }
    }

    
    private void Die() {
        isDead = true;

        // 死亡エフェクト
        if (deathEffectPrefab != null) {
            Instantiate(
                deathEffectPrefab,
                transform.position,
                Quaternion.identity
            );
        }

        Debug.Log("敵を倒した！");

        // 敵オブジェクトを削除する
        Destroy(gameObject);
    }
}
