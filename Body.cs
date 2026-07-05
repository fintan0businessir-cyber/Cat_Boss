using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using Blender.Utility;

namespace Fintan_Mod;

public class Body
{
    public void Init()
    {

        On.MouseLevelCat.claw_cr += claw_cr;        
        On.LevelProperties.Mouse.CreateTimeline += Mouse;        
        On.MouseLevel.Start += Start;        

        AssetHelper.AddPersistentPath(AssetHelper.LoaderType.Multiple, "Fintan_Mod:cat");
    }

    //START

    private IEnumerator claw_cr(On.MouseLevelCat.orig_claw_cr orig, MouseLevelCat self, bool left)
	{
		LevelProperties.Mouse.Claw p = self.properties.CurrentState.claw;
		MouseLevelCatPaw paw = (!left) ? self.rightPaw : self.leftPaw;
		float totalPawAttackTime = 0.584f + 2f * p.holdGroundTime;
		float totalPawLeaveTime = 0.584f * p.moveSpeed / p.leaveSpeed;
		float headMoveBackTime = p.holdGroundTime + totalPawLeaveTime + 0.417f;
		self.animator.SetTrigger((!left) ? "StartClawRight" : "StartClawLeft");
		yield return self.animator.WaitForAnimationToStart(self, (!left) ? "Claw_Right_Start" : "Claw_Left_Start", 2, false);
		yield return CupheadTime.WaitForSeconds(self, p.attackDelay);
		paw.Attack(p);
		self.StartCoroutine(self.spawnFallingObjects_cr(left));
		yield return self.StartCoroutine(self.tween_cr(self.head.transform, self.headStartPos, self.headMoveTransform.localPosition, Quaternion.identity, self.headMoveTransform.rotation, EaseUtils.EaseType.easeOutQuad, totalPawAttackTime));
		self.StartCoroutine(self.tween_cr(self.head.transform, self.headMoveTransform.localPosition, self.headStartPos, self.headMoveTransform.rotation, Quaternion.identity, EaseUtils.EaseType.easeInOutSine, headMoveBackTime));
		yield return CupheadTime.WaitForSeconds(self, headMoveBackTime - 0.417f);
		self.animator.SetTrigger("Continue");
		yield return self.animator.WaitForAnimationToEnd(self, (!left) ? "Claw_Right_End" : "Claw_Left_End", 2, false, true);
		yield return CupheadTime.WaitForSeconds(self, p.hesitateAfterAttack);
		self.state = MouseLevelCat.State.Idle;
		yield break;

    }
    private static Level.Timeline Mouse(On.LevelProperties.Mouse.orig_CreateTimeline orig, LevelProperties.Mouse self, Level.Mode mode)
    {
        Level.Timeline timeline = new Level.Timeline();
        timeline.health = 2500f;
        return timeline;
    }
    private void Start(On.MouseLevel.orig_Start orig, MouseLevel self)
	{
		orig(self);
        self.mouseCan.transform.SetPosition(-2000, 0);
        self.mouseCan.StopAllCoroutines();
        self.mouseCan.GetComponent<Animator>().speed = 0;
        //self.StopAllCoroutines();
        GameObject cat = new GameObject("cat");
        foreach (Object obj in MultiLoader.Instance.loadedAssets["Fintan_Mod:cat"].asset)
            if (obj is GameObject)
                cat = GameObject.Instantiate(obj as GameObject);
        if (cat.GetComponent<SpriteRenderer>() == null)
        {
            Plugin.Log("Failed to load cat asset.");
            return;
        }
        cat.transform.SetScale(-100, 100, 1);
        cat.transform.SetPosition(400, -100);
        FixShader(cat);
        cat.AddComponent<Fintan_Mod.cat>();
        cat.GetComponent<HitFlash>().self = new HitFlash.RendererProperties(cat.GetComponent<SpriteRenderer>());
        cat.GetComponent<HitFlash>().damageColor = new Color(0.5f, 1f, 1f, 1f);
        cat.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;
        //foreach (Object obj in MultiLoader.Instance.loadedAssets["Fintan_Mod:cat"].asset)
        //{
        //    Plugin.Log("Checking");
        //    if (obj is Sprite)
        //    {
        //        cat.GetComponent<SpriteRenderer>().sprite = obj as Sprite;
        //        Plugin.Log("Found a sprite");
        //    }
        //}

    }

    public static void FixShader(GameObject obj)
    {
        SpriteRenderer spriteRenderer = obj.GetComponent<SpriteRenderer>();
        Shader errorShader = Shader.Find("Hidden/InternalErrorShader");
        Shader defaultShader = Shader.Find("Sprites/Default");
        if (spriteRenderer != null && spriteRenderer.material.shader == errorShader)
        {
            spriteRenderer.material = new Material(defaultShader);
        }
    }
}

