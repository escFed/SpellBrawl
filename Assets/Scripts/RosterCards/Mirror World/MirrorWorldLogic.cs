using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// The effect is parented to the afflicted character, so its lifetime and visuals stay together.
public class MirrorWorldLogic : MonoBehaviour
{
    [SerializeField] private SpriteRenderer mirrorImage;
    [SerializeField] public float effectDuration = 5f;

    [SerializeField] private Color alpha;

    private CharacterCoordinator target;
    private CharacterCoordinator caster;

    private CharacterAI ai;



    private void Start()
    {
        if (mirrorImage != null)
        {
            mirrorImage.enabled = true;
            mirrorImage.color = Color.white;
        }
    }
    public void Initialize(CharacterCoordinator caster, CharacterCoordinator target)
    {
        this.caster = caster;
        this.target = target;
        
    }






    public IEnumerator MirrorCorroutine(float duration, CharacterCoordinator affected)
    {
        effectDuration = duration;
        duration = Mathf.Max(0f, duration);

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            yield return null;




            mirrorImage.enabled = true;
            affected.GetComponent<CharacterMovement>().moveSpeedMultiplier = -1f;
            transform.position = affected.transform.position + new Vector3(0f, 1f, 0f);


        }


        mirrorImage.enabled = false;
        affected.GetComponent<CharacterMovement>().moveSpeedMultiplier = 1f;

    }



    
}


   
