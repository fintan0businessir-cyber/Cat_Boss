using IL;
using On;
using Rewired;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using static Fintan_Mod.LoadPlayers.TheEarthisFlat;

namespace Fintan_Mod;

public class cat : AbstractLevelEntity
{
    private DamageReceiver damageReceiver;

    private DamageDealer damageDealer;

    private float Health = 2500;



    private float SpeedY = 0;

    private bool facingLeft = true;




    public override void Awake()
    {
        base.Awake(); Plugin.Log(" 1 ");
        this.Health = 2500; Plugin.Log(" 2 ");
        this.damageDealer = DamageDealer.NewEnemy(); Plugin.Log(" 3 ");
        this.damageReceiver = this.GetComponent<DamageReceiver>(); Plugin.Log(" 4 ");
        this.damageReceiver.OnDamageTaken += this.OnDamageTaken; Plugin.Log(" 5 ");
        this.StartCoroutine(attack_cr()); Plugin.Log(" 7 ");
        //StartCoroutine(TemporaryInputChecker());
    }

    private void OnDamageTaken(DamageDealer.DamageInfo info)
    {
        Health -= info.damage;
        Level.Current.timeline.DealDamage(info.damage);

        if (Health < 0) Level.Current.zHack_OnWin();
    }

    public override void OnCollisionPlayer(GameObject hit, CollisionPhase phase)
    {
        base.OnCollisionPlayer(hit, phase);
        if (phase != CollisionPhase.Exit)
        {
            this.damageDealer.DealDamage(hit);
        }
    }

    public void Update()
    {
        if (this.damageDealer != null)
        {
            this.damageDealer.Update();
        }
    }

    private IEnumerator attack_cr()
    {
        MouseLevel level = Level.Current as MouseLevel;

        DragonLevelTail tail = dragonTail.GetComponentInChildren<DragonLevelTail>();
        DragonLevelTail tailTwo = GameObject.Instantiate(tail);

        yield return new WaitForSeconds(4);

        GameObject.Destroy(level.mouseCan);

        StartCoroutine(pollen_cr());

        while (true)
        {
            level.cat.leftPaw.Attack(new LevelProperties.Mouse.Claw(0.1f, 1050, 0.5f, 600, new string[]
                {
                    "50,250,450,650,850,1050,1250",
                    "1200,1000,800,600,400,200,0"
                }, 30f, 800f, 0.6f, 1f));
            yield return new WaitForSeconds(1.7f);
            tail.enabled = true;
            tail.transform.SetPosition(0, 0);
            tail.StartCoroutine(tail.go_cr(1, 0.5f, 0.1f, 0.2f));

            level.cat.leftPaw.Attack(new LevelProperties.Mouse.Claw(0.1f, 1050, 0.5f, 600, new string[]
            {
                            "50,250,450,650,850,1050,1250",
                            "1200,1000,800,600,400,200,0"
            }, 30f, 800f, 0.6f, 1f));
            yield return new WaitForSeconds(1.7f);
            tailTwo.enabled = true;
            tailTwo.transform.SetPosition(0, 0);
            tailTwo.StartCoroutine(tailTwo.go_cr(1, 0.5f, 0.1f, 0.2f));
        }
    }

    private IEnumerator pollen_cr()
    {
        while (true)
        {
            yield return new WaitForSeconds(0.8f);
            pollen.SetActive(true);
            FlowerLevelPollenProjectile pollen_temp = pollen.GetComponent<FlowerLevelPollenProjectile>().Create(new Vector3(-150, 360), MathUtils.DirectionToAngle(Level.Current.players[0].transform.position - new Vector3(-150, 360)), 500) as FlowerLevelPollenProjectile;
            pollen.SetActive(false);
            StartCoroutine(pollen_temp.spawn_petals_cr(0));
            if (Rand.Bool() && Rand.Bool())
            {
                pollen_temp.SetParryable(true);
                pollen_temp.animator.Play("Pink_Idle");
            }
        }
    }
}

