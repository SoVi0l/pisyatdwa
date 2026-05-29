using UnityEngine;
using System.Collections.Generic;

public class golovaNeSmotret : MonoBehaviour
{
    [SerializeField] private Transform headTransform;
    [SerializeField] private CharacterController characterController;
    [SerializeField] private float detectionDistance = 0.3f;
    [SerializeField] private LayerMask walz;
    [SerializeField] private float pushBackStrength = 2f;

    private List<RaycastHit> detectedHits = new();
    private List<RaycastHit> PreformDetection(Vector3 position, float distance, LayerMask mask)
    {
        List<RaycastHit> allHits = new();

        // ВАЖНО: теперь направления берутся от ПОВОРОТА ГОЛОВЫ (headTransform), а не тела!
        Vector3 forwardDir = headTransform.forward;
        Vector3 rightDir = headTransform.right;

        // Обнуляем Y, чтобы лучи не стреляли в потолок или пол при наклоне головы
        forwardDir.y = 0;
        rightDir.y = 0;
        forwardDir.Normalize();
        rightDir.Normalize();

        List<Vector3> directions = new() { forwardDir, rightDir, -rightDir };

        RaycastHit hit;
        foreach (var dir in directions)
        {
            // Для визуализации в окне Scene (чтобы ты видела, куда бьют лучи)
            Debug.DrawRay(position, dir * distance, Color.green);

            if (Physics.Raycast(position, dir, out hit, distance, mask))
            {
                allHits.Add(hit);
            }
        }

        return allHits;
    }

    private void Update()
    {
        detectedHits = PreformDetection(headTransform.position, detectionDistance, walz);
        if (detectedHits.Count <= 0)
            return;

        Vector3 pushBackDir = CalculatePushBackDirection();

        characterController.Move(
        pushBackDir.normalized * pushBackStrength * Time.deltaTime);
    }

    private Vector3 CalculatePushBackDirection()
    {
        Vector3 combinedNormal = Vector3.zero;
        foreach (var hitPoint in detectedHits)
        {
            combinedNormal +=
            new Vector3(hitPoint.normal.x, 0, hitPoint.normal.z);
        }

        return combinedNormal;
    }

}