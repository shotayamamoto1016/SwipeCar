using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;

    //カメラがどの位置で配置するか決めるオフセット
    //カメラがプレイヤの前に配置されないようにz軸を負の値に設定
    public Vector3 offset = new Vector3(0, 2, -10);

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    //LateUpdate()はUpdate()の後に毎フレーム呼ばれる
    void LateUpdate()
    {
        if(target != null)
        {
            Vector3 newpos = target.position + offset;

            //カメラが上下しすぎないように制御する
            //Clamp(value, min, max)は、指定範囲に制御する関数
            newpos.y = Mathf.Clamp(newpos.y, 0f, 50f);

            //カメラの位置を更新する
            transform.position = newpos;
        }
    }
}
