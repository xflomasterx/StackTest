using UnityEngine;
using System.Collections;
using TMPro;

public class PlatesManager : MonoBehaviour
{
[Header("Settings")]
    public float blockHeight = 0.5f;
    public Material blockMaterial; 
    public TextMeshProUGUI scoreText;
    public float cameraMoveSpeed = 2.0f;
    public float blockMoveSpeed = 2.0f;
    public float blockScale = 3.0f;
    
    private GameObject[] pool;
    private int poolIndex = 0;
    private GameObject[] ShardsPool;
    private int shardsPoolIndex = 0;
    private Transform lastBlock;
    private Transform currentBlock;
    private int score = -1;

    
    private Vector3 currentSize; // Начальный размер
    private bool movingOnX = true;  
    bool isCLickAllowed = true;
    bool isGameOver = false;

    void Start()
    {
        pool = new GameObject[15];
        currentSize = new Vector3(blockScale, blockHeight, blockScale);
        for(int i = 0; i < pool.Length; i++)
        {
            pool[i] = GameObject.CreatePrimitive(PrimitiveType.Cube);
            pool[i].GetComponent<Renderer>().material = blockMaterial;
            pool[i].SetActive(true);
            pool[i].transform.position = new Vector3(0, -8.5f+(float)i*blockHeight, 0); // Начальная платофрма
            pool[i].transform.localScale = currentSize;
        }
        lastBlock = pool[pool.Length-1].transform;
        currentBlock = pool[0].transform;

        ShardsPool = new GameObject[5];
            for(int i = 0; i < ShardsPool.Length; i++)
            {
                ShardsPool[i] = GameObject.CreatePrimitive(PrimitiveType.Cube);
                ShardsPool[i].GetComponent<Renderer>().material = blockMaterial;
                ShardsPool[i].AddComponent<Rigidbody>();
                ShardsPool[i].SetActive(false);
                ShardsPool[i].transform.position = new Vector3(-100f, -20f, -100f); // Спрятать шарды под землей
            }

    }
    public void Click()
    {
        if (!isCLickAllowed) return;
        movingOnX = !movingOnX;
        isCLickAllowed = false;
        StartCoroutine(ShiftCamera());
        IncrementScore();


    }
    void IncrementScore()
    {
        score++;
        scoreText.text = score.ToString("D2");
    }
    IEnumerator ShiftCamera()
    {
        float lastCameraY = Camera.main.transform.position.y;
        while (Camera.main.transform.position.y < lastCameraY + 0.5f)
        {
            Camera.main.transform.position += new Vector3(0, Time.deltaTime * cameraMoveSpeed, 0);
            yield return null;
        }
        if (!isGameOver)
            SpawnBlock();
        else
        {        
            scoreText.text = score.ToString("D2")+"\nGame Over!";
        }


    }
     void MoveBlockOnTop()
    {
        if (lastBlock != null)
        {
            currentBlock.localScale = lastBlock.localScale;
            currentBlock.position =  new Vector3(0 + (movingOnX?blockScale:lastBlock.position.x), lastBlock.position.y + blockHeight, 0 + (!movingOnX?blockScale:lastBlock.position.z));
        }   
        else
        {
               currentBlock.localScale = lastBlock.localScale;
            currentBlock.position = new Vector3(0.0f + (movingOnX?blockScale:lastBlock.position.x), blockHeight / 2.0f, 0.0f + (!movingOnX?blockScale:lastBlock.position.z));
        }
    }
    void UpdatePoolIndex()
    {
        poolIndex = (poolIndex + 1) % pool.Length;
        lastBlock = currentBlock;
        currentBlock = pool[poolIndex].transform;
    }
    void UpdateShardsPoolIndex()
    {
        shardsPoolIndex = (shardsPoolIndex + 1) % ShardsPool.Length;
    }
     void SpawnBlock()
    {
        
        MoveBlockOnTop();
        isCLickAllowed = true;
        StartCoroutine(MoveTopBlock());
        
        
    }
     IEnumerator MoveTopBlock()
    {
        while (isCLickAllowed)
        {
            if (movingOnX)
            {
                currentBlock.position -= new Vector3(Time.deltaTime * blockMoveSpeed, 0, 0);
                if (currentBlock.position.x < -6.0f) currentBlock.position = new Vector3(3.0f, currentBlock.position.y, currentBlock.position.z);
            }
            else
            {
                currentBlock.position -= new Vector3(0, 0, Time.deltaTime * blockMoveSpeed);
                if (currentBlock.position.z < -6.0f) currentBlock.position = new Vector3(currentBlock.position.x, currentBlock.position.y, 3.0f);
            }
            yield return null;
        }
        RecalculateBlockSize();
        UpdatePoolIndex();
    }
    void RecalculateBlockSize()
    {
        if (lastBlock == null) return;
        Vector3 lastSize = lastBlock.localScale;
        Vector3 lastPos = lastBlock.position;
        Vector3 currentPos = currentBlock.position;

        float delta = !movingOnX ? Mathf.Abs(currentPos.x - lastPos.x) : Mathf.Abs(currentPos.z - lastPos.z);
        float newSize = (!movingOnX ?lastBlock.localScale.x:lastBlock.localScale.z) - delta;

        if (newSize <= 0.05f)
        {
            // Игра окончена
            Debug.Log("Game Over!");
            isGameOver = true;

        }
        else
        {
            if (!movingOnX)
            {
                currentSize = new Vector3(newSize, blockHeight, lastBlock.localScale.z);
                currentBlock.localScale = currentSize;
                currentBlock.position = new Vector3((lastPos.x + currentPos.x) / 2.0f, currentPos.y, currentPos.z);
                Vector3 shardSize = new Vector3(delta, blockHeight, lastSize.z);
                Vector3 shardPos = new Vector3((lastPos.x-currentPos.x)/2f+currentPos.x + (currentPos.x<lastPos.x ? -lastSize.x/2f : lastSize.x/2f), currentPos.y, currentPos.z);
                SpawnShard(shardPos, shardSize);
            }
            else
            {
                currentSize = new Vector3(lastBlock.localScale.x, blockHeight, newSize);
                currentBlock.localScale = currentSize;
                currentBlock.position = new Vector3(currentPos.x, currentPos.y, (lastPos.z + currentPos.z) / 2.0f);
                Vector3 shardSize = new Vector3(lastSize.x, blockHeight, delta);
                Vector3 shardPos = new Vector3(currentPos.x, currentPos.y, (lastPos.z-currentPos.z)/2f+currentPos.z + (currentPos.z<lastPos.z ? -lastSize.z/2f : lastSize.z/2f));
                SpawnShard(shardPos, shardSize);
            }
        }
    }
    void SpawnShard(Vector3 position, Vector3 size)
    {
       
        GameObject shard = ShardsPool[shardsPoolIndex];
        shard.GetComponent<Rigidbody>().linearVelocity = Vector3.zero; // Сбросить скорость
        shard.GetComponent<Rigidbody>().angularVelocity = Vector3.zero; // Сбросить угловую скорость
        shard.GetComponent<Rigidbody>().Sleep(); // Усыпить Rigidbody, чтобы он не двигался до следующего кадра
        shard.transform.rotation = Quaternion.identity; // Сбросить вращение

        shard.transform.position = position;
        shard.transform.localScale = size;
        shard.SetActive(true);
        shard.GetComponent<Rigidbody>().WakeUp(); // Пробудить Rigidbody, чтобы он начал двигаться
        shard.name = "Shard " + score.ToString("D2");
       // StartCoroutine(HideShardAfterTime(shard));
        UpdateShardsPoolIndex();
    }
}

