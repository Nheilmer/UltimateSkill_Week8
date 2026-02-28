using JetBrains.Annotations;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI.Table;

public class Player : MonoBehaviour
{

    [SerializeField] float speed;
    [SerializeField] float cameraSmooth;
    [SerializeField] GameObject cameraBase;

    // Skill details
    [SerializeField] GameObject SKillPrefab;
    [SerializeField] GameObject UltiSkillPrefab;
    [SerializeField] GameObject MousePointer;
    
    [SerializeField] int bulletCount;
    [SerializeField] float skillDelay;
    [SerializeField] float skillOffsetDistance;
    [SerializeField] Transform bulletPos;

    // Pooled Projectiles
    [SerializeField] public ObjectPooler skillBullets;
    [SerializeField] public ObjectPooler ultiBullets;
    [SerializeField] public ObjectPooler enemyPool;
    [SerializeField] public Vector3 Enemy_Spawn_Radius;
    [SerializeField] public float spawn_Delay;
    [SerializeField] public float current_Delay;

    // Local Variables
    [SerializeField] bool debug = true;
    Rigidbody rb;
    float x;
    float z;
    Vector3 dir;
    Ray mousePos;
    Vector3 mousePoint;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        rb = gameObject.GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update() {
        if (current_Delay < spawn_Delay) current_Delay += Time.deltaTime;
        if (current_Delay >= spawn_Delay) {
            EnemyScript entity = enemyPool.getFromPool().GetComponent<EnemyScript>();
            if (entity.player == null) entity.player = transform;
            entity.transform.SetPositionAndRotation(
                new Vector3(
                    UnityEngine.Random.Range(-Enemy_Spawn_Radius.x, Enemy_Spawn_Radius.x), 
                    1, 
                    UnityEngine.Random.Range(-Enemy_Spawn_Radius.z, Enemy_Spawn_Radius.z)),
                Quaternion.identity);
            entity.gameObject.SetActive(true);
            current_Delay = 0;
        }

        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        Plane groundPlane = new Plane(Vector3.up, Vector3.zero);
        float rayDistance;
        if (groundPlane.Raycast(ray, out rayDistance)) {
            Vector3 point = ray.GetPoint(rayDistance);
            MousePointer.transform.position = point;
        }
    }

    private void LateUpdate() {
        cameraBase.transform.position = Vector3.Lerp(cameraBase.transform.position, rb.position, cameraSmooth * Time.deltaTime);
        Vector3 pointDir = (MousePointer.transform.position - rb.position).normalized;
        transform.rotation = Quaternion.Euler(0, Mathf.Atan2(pointDir.x, pointDir.z) * Mathf.Rad2Deg, 0);
    }

    private void FixedUpdate() {
        if (dir != Vector3.zero) {
            rb.MovePosition(rb.position + dir * speed * Time.fixedDeltaTime );
        }
        if (debug) Debug.Log($"Player Move Velocity: {rb.linearVelocity}");
    }

    public void MovePlayer() {
        x = Input.GetAxisRaw("Horizontal");
        z = Input.GetAxisRaw("Vertical");
        dir = new Vector3(x, 0, z).normalized;
    }

    public void ShootNormalSkill() {
        Vector3 pointDir = (MousePointer.transform.position - rb.position).normalized;
        Quaternion rot = Quaternion.Euler(0, Mathf.Atan2(pointDir.x, pointDir.z) * Mathf.Rad2Deg, 0);

        // Call a bullet and move it
        BulletScript bullet = skillBullets.getFromPool().GetComponent<BulletScript>();
        bullet.transform.SetPositionAndRotation(bulletPos.position, rot);
        bullet.gameObject.SetActive(true);
        bullet.Shoot();
    }

    public void ShootUltiSkill() {
        float angleStep = 360f / bulletCount;
        for (int i = 0; i < bulletCount; i++) {
            float angle = i * angleStep;
            Vector3 dir = new Vector3(
                Mathf.Sin(angle * Mathf.Deg2Rad),
                0,
                Mathf.Cos(angle * Mathf.Deg2Rad) );

            Vector3 spawnPos = rb.position + dir * skillOffsetDistance;
            
            // Call a bullet and move it
            UltiSkillBullet bullet = ultiBullets.getFromPool().GetComponent<UltiSkillBullet>();
            bullet.transform.SetPositionAndRotation(spawnPos, Quaternion.LookRotation(dir));
            bullet.gameObject.SetActive(true);
            bullet.Shoot();
        }
    }
}
