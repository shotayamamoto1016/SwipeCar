
using UnityEngine;
//LoadSceneを使うために必要
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class CarController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    Rigidbody2D rigid2D;

    //ゲームオブジェクトの移動速度を決める
    float jampForce = 600.0f;

    //車が走るときの力を30に設定
    float runForce = 30.0f;

    //車が走るときの最大速度を設定
    float maxrunSpeed = 5.0f;

    float speedIncrease = 1f;

    float distanceInterval = 100f;

    private float startPosX;

    private float nextTarget;


    //float型は少数のみを入れれる箱で、変数のspeedは0で初期化
    float speed = 0;
    //2次元ベクトルを保持し、初期位置を表す
    //Vector2 startPos;

    //ゲーム開始時の座標
    //Vector2 firstPos;


    //ゲームは起動したら一番最初に一回だけ呼ばれるメッソド
    void Start()
    {
        //ゲームのフレームレートを60に設定
        Application.targetFrameRate = 60;

        this.rigid2D = GetComponent<Rigidbody2D>();

        startPosX = transform.position.x;

        nextTarget = distanceInterval;

        //車の初期位置を設定
        //firstPos = transform.position;
    }


    // Update is called once per frame

    //startメソッドの後に呼ばれるメソッド
    //一秒間に60回という高速で何度も呼ばれるメソッド
    void Update()
    {
        float distance = transform.position.x - startPosX;

        //ジャンプする
        if (Input.GetMouseButtonDown(0) && this.rigid2D.linearVelocityY == 0)
        {
            this.rigid2D.AddForce(transform.up * this.jampForce);
            //効果音発生
            GetComponent<AudioSource>().Play();

        }

        //右に移動する
        if (this.rigid2D.linearVelocityX < this.maxrunSpeed)
        {
            this.rigid2D.AddForce(transform.right * this.runForce);

            if(distance >= nextTarget)
            {
                //100mごとにスピードアップ
                maxrunSpeed += speedIncrease;

                //次の目標を追加する
                nextTarget += distanceInterval;

                Debug.Log("スピードアップ! maxrunSpeed =" + maxrunSpeed);
            }
        }
        
        if (transform.position.y < -10)
        {
            SceneManager.LoadScene("GameOverScene");
        }
       

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Goal"))
        {
            SceneManager.LoadScene("GameClearScene");
        }
    }
}
