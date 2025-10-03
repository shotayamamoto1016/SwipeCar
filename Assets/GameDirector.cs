using UnityEngine;
//TextMeshProを使うために必要
using TMPro;


public class GameDirector : MonoBehaviour
{
    //GameObjectはunityのゲームオブジェクトを表す基本クラス
    GameObject car;
    GameObject flag;
    GameObject distance;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    //ゲームが起動したら一番最初に一回だけ呼ばれるメソッド
    void Start()
    {
        //GameObject.Find("car_0")はシーン内で名前が"car_0"のオブジェクトを探す関数
        this.car = GameObject.Find("car_0");
        this.flag = GameObject.Find("flag_0");
        this.distance = GameObject.Find("distance");
    }

    // Update is called once per frame
    //一秒間に何度も高速で呼ばれるメソッド
    void Update()
    {
        //flag.transform.position.xでflagが持つ座標を表す
        float length = this.flag.transform.position.x - this.car.transform.position.x;

        //GetComponentメソッドはゲームオブジェクトに対して「○○コンポーネントください」と要求するメソッド
        //ToString("f2")は小数点以下2桁での文字列を変換するメソッド
        this.distance.GetComponent<TextMeshProUGUI>().text = "Distance : " + length.ToString("F2") + "m";
    }
}
