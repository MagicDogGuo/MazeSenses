using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class DistanceInteract : MonoBehaviour
{
    public AudioClip[] clips;

    public AudioSource AS_1;
    public AudioSource AS_2;
    public AudioSource AS_GoalArrival;


    public GameObject Obj_A;
    public GameObject Obj_B;
    public GameObject[] Obj_Block;
    public float InteractDistance_Goal;
    public float InteractDistanceBlock;

    // InputField soundOffset;
    public InputField MinDis;
    public InputField MaxDis;
    public Text DisTxt;

    public Button CheckBtn;
    public Button RestartBtn;
    public GameObject NullObj;


    float currentDistanceA_B;
    float currentDistanceA_Camera;

    float currentDistanceA_Block0;
    float currentDistanceA_Block1;
    float currentDistanceA_Block2;
    float currentDistanceA_Block3;
    float currentDistanceA_Block4;
    float currentDistanceA_Block5;


    bool isCheckInteract =false;




    private void Start()
    {
        isCheckInteract = false;
        AS_1.volume = 0;
        CheckBtn.onClick.AddListener(CheckObj_block);
        RestartBtn.onClick.AddListener(OnRestartBtn);
    }


    // Update is called once per frame
    void Update()
    {
        currentDistanceA_B = Vector3.Distance(Obj_A.transform.position, Obj_B.transform.position);
        currentDistanceA_Camera = Vector3.Distance(Obj_A.transform.position, this.transform.position);
        currentDistanceA_Block0 = Vector3.Distance(Obj_A.transform.position, Obj_Block[0].transform.position);
        currentDistanceA_Block1 = Vector3.Distance(Obj_A.transform.position, Obj_Block[1].transform.position);
        currentDistanceA_Block2 = Vector3.Distance(Obj_A.transform.position, Obj_Block[2].transform.position);
        currentDistanceA_Block3 = Vector3.Distance(Obj_A.transform.position, Obj_Block[3].transform.position);
        currentDistanceA_Block4 = Vector3.Distance(Obj_A.transform.position, Obj_Block[4].transform.position);
        currentDistanceA_Block5 = Vector3.Distance(Obj_A.transform.position, Obj_Block[5].transform.position);

        //靠近障礙時會發出聲音的距離
        InteractDistanceBlock = float.Parse(MinDis.text);

        float CamDisTranlateMin = MapValue(65, 95, 16f, 25f, currentDistanceA_Camera);//10的時候要對應多少，60的時候要對應多少(總共需要四個數值<兩個最小距離，兩個最大距離>)
        float CamDisTranlateMax = MapValue(65, 95, 55f, 60f, currentDistanceA_Camera);
        float currentDistanceA_BMap = MapValue(CamDisTranlateMin, CamDisTranlateMax, 0f, 1f, currentDistanceA_B);

        //float currentDistanceA_BMap = MapValue(float.Parse(MinDis.text), float.Parse(MaxDis.text), 0f, 1f, currentDistanceA_B);
        //float currentDistanceA_CameraMap = MapValue(5.643186f, 70.5824f,1f, 0f, currentDistanceA_Camera);


        if (Obj_A.GetComponent<MeshRenderer>().enabled == false || Obj_A.GetComponent<MeshRenderer>().enabled == false) return;

       // Debug.Log("currentDistanceA_Camera:"+ currentDistanceA_Camera + "[currentDistanceA_B]:"+ currentDistanceA_B  + "XXcurrentDistanceA_BMap:" + currentDistanceA_BMap); //"currentDistance" +currentDistance);
        DisTxt.text ="A_BDis:" + currentDistanceA_B + "\nCam_ADis:"+ currentDistanceA_Camera
            + "\ncurrentDistanceA_Block0"+ currentDistanceA_Block0
            + "\ncurrentDistanceA_Block1" + currentDistanceA_Block1
            + "\ncurrentDistanceA_Block2" + currentDistanceA_Block2
            + "\ncurrentDistanceA_Block3" + currentDistanceA_Block3
            + "\ncurrentDistanceA_Block4" + currentDistanceA_Block4
            + "\ncurrentDistanceA_Block5" + currentDistanceA_Block5;        ;


        if ( currentDistanceA_Block0 < CamDisTranlateMin-3 ||
            currentDistanceA_Block1 < CamDisTranlateMin-3 ||
            currentDistanceA_Block2 < CamDisTranlateMin-3 ||
            currentDistanceA_Block3 < CamDisTranlateMin-3 ||
            currentDistanceA_Block4 < CamDisTranlateMin-3 ||
            currentDistanceA_Block5 < CamDisTranlateMin-3)
        {
            if(AS_1.clip != clips[1])
            {
                AS_1.clip = clips[1];
                AS_1.volume = 1;
                
                AS_1.Play();
            }       
        }
        else
        {
            AS_1.volume = 1 - currentDistanceA_BMap; //* this.transform.position.y);
            AS_2.volume = currentDistanceA_BMap; //* this.transform.position.y;

            if (AS_1.clip != clips[0])
            {
                AS_1.clip = clips[0];
                AS_1.Play();

            }

            if (AS_1.volume >0.99f && !isCheckInteract)
            {
                isCheckInteract = true;
             
                AS_GoalArrival.Play();

                //AS_2.volume = 0;

                Debug.Log("距離到了");

                //Obj_A.GetComponent<SkinnedMeshRenderer>().enabled = false;
                //Obj_B.GetComponent<SkinnedMeshRenderer>().enabled = false;

            }
            //if (AS_1.volume < 0.95)
            //{
            //    AS_GoalArrival.Stop();
            //}
            //if (isCheckInteract)
            //{
            //    isCheckInteract = false;

                //    Debug.Log("距離遠離");

                //    //Obj_A.GetComponent<SkinnedMeshRenderer>().enabled = true;
                //    //Obj_B.GetComponent<SkinnedMeshRenderer>().enabled = true;
                //}
        }

    }

    void CheckObj_block()
    {
        foreach(var _blocks in Obj_Block)
        {
            _blocks.transform.parent = NullObj.transform;
        }
    }

    void OnRestartBtn()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public float MapValue(float a0, float a1, float b0, float b1, float a)
    {
        return b0 + (b1 - b0) * ((a - a0) / (a1 - a0));
    }


}
