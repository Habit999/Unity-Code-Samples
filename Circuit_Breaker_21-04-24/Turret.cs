using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Turret : MonoBehaviour
{
	public bool disabled;
	
	[SerializeField] Transform turretGun;
	[SerializeField] GameObject bulletPrefab;
	[SerializeField] Transform bulletSpawnPoint;
	[SerializeField] float rotationSpeed;
	[SerializeField] float bulletFireForce;
	[SerializeField] float fireBufferTime;
	[SerializeField] float bulletDespawnTime;
	
	Queue<GameObject> bulletObjectPool = new Queue<GameObject>();
	
	Transform player;
	
	Vector3 gunRotation;
	
	float despawnTimer;
	
	bool isInRange;
	bool canFire;
	bool playedAimSound = false;

	//Insert Audio variables here
	
	void Start()
	{
		despawnTimer = bulletDespawnTime;
		
		isInRange = false;
		canFire = true;
	}
	
	void Update()
	{
		if(!disabled)
		{
			EnabledBehaviour();
		}
	}
	
	void EnabledBehaviour()
	{
		if(player == null) player = GameObject.FindWithTag("Player").transform;
		
		if(isInRange)
		{
			if (!playedAimSound)
			{
				AkSoundEngine.PostEvent("Ev_Turret_Aim", gameObject);
				playedAimSound = true;

            }
            Vector3 targetDirection = (player.position - turretGun.position).normalized;
			gunRotation = Vector3.RotateTowards(turretGun.forward, targetDirection, rotationSpeed, 0);
			turretGun.rotation = Quaternion.LookRotation(gunRotation);

			//Insert Audio for Turret Aiming
			
			if(canFire)
			{
                AkSoundEngine.PostEvent("Ev_Turret_Fire", gameObject);
                GameObject bullet = Instantiate(bulletPrefab, bulletSpawnPoint.position, Quaternion.Euler(0, 0, 0));
				bullet.GetComponent<Rigidbody>().AddForce(turretGun.forward * (bulletFireForce * 1000));
				bulletObjectPool.Enqueue(bullet);
				StartCoroutine(FireBuffer());

				//Insert Audio for Turret fire and Projectile Whistle
			}
			
			if(bulletObjectPool.Count > 0)
			{
				despawnTimer -= 1 * Time.deltaTime;
				if(despawnTimer <= 0)
				{
					Destroy(bulletObjectPool.Dequeue());
					despawnTimer = bulletDespawnTime;
				}
			}
		}
	}
	
	IEnumerator FireBuffer()
	{
		canFire = false;
		yield return new WaitForSeconds(fireBufferTime);
        AkSoundEngine.PostEvent("Ev_Turret_Riser_Before_Fire", gameObject);
        canFire = true;
	}
	
	void OnTriggerStay(Collider col)
	{
		if(col.gameObject == player.gameObject) isInRange = true;
	}
	
	void OnTriggerExit(Collider col)
	{
		if(col.gameObject == player.gameObject) isInRange = false;
		playedAimSound = false;

    }
}
