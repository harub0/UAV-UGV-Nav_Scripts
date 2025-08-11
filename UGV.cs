using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.MLAgents;
using Unity.MLAgents.Sensors;
using Unity.MLAgents.Actuators;

public class UGV : Agent
{
    Rigidbody rBody;
    public Transform Obstacle;

    void Start () {
        rBody = GetComponent<Rigidbody>();
    }

    public override void OnEpisodeBegin()
    {
        this.rBody.angularVelocity = Vector3.zero;
        this.rBody.velocity = Vector3.zero;
        this.transform.localPosition = new Vector3(0, 0.5f, 0);
        this.transform.rotation = Quaternion.identity;

        // Move the target to a new spot
        Obstacle.localPosition = new Vector3(Random.Range(-3, 3), 0.5f, Random.Range(6, 14));
    }

    public override void CollectObservations(VectorSensor sensor)
    {
        // Obstacle and Agent positions
        sensor.AddObservation(Obstacle.localPosition);
        sensor.AddObservation(this.transform.localPosition);

        // Agent velocity
        sensor.AddObservation(rBody.velocity.x);
        sensor.AddObservation(rBody.velocity.z);
    }

    public float moveSpeed = 5.0f;
    public float turnSpeed = 100.0f;
    float goalZThreshold = 30.0f;

    public override void OnActionReceived(ActionBuffers actionBuffers)
    {
        float move = Mathf.Clamp(actionBuffers.ContinuousActions[0], -1f, 1f);  // 前後移動
        float turn = Mathf.Clamp(actionBuffers.ContinuousActions[1], -1f, 1f);  // 左右旋回

        Vector3 forwardMove = this.transform.forward * move * moveSpeed * Time.fixedDeltaTime;
        rBody.MovePosition(rBody.position + forwardMove);

        Quaternion turnRotation = Quaternion.Euler(0f, turn * turnSpeed * Time.fixedDeltaTime, 0f);
        rBody.MoveRotation(rBody.rotation * turnRotation);

        if (this.transform.localPosition.z >= goalZThreshold)
        {
            SetReward(1.0f);
            EndEpisode();
        }

        else if (this.transform.localPosition.y < 0)
        {
            SetReward(-1.0f);
            EndEpisode();
        }
    }

    public override void Heuristic(in ActionBuffers actionsOut)
    {
        var continuousActionsOut = actionsOut.ContinuousActions;
        continuousActionsOut[0] = Input.GetAxis("Vertical");
        continuousActionsOut[1] = Input.GetAxis("Horizontal");
    }
}
