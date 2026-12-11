using System;
using System.Collections;
using UnityEngine;

namespace CraftingAnims;

public class CrafterController : MonoBehaviour
{
	[HideInInspector]
	public Animator animator;

	[HideInInspector]
	public CrafterShowItem showItem;

	[HideInInspector]
	public GUIControls guiControls;

	[HideInInspector]
	public Rigidbody rb;

	public CrafterState charState;

	public float animationSpeed = 1f;

	public GameObject hatchet;

	public GameObject hammer;

	public GameObject fishingpole;

	public GameObject shovel;

	public GameObject box;

	public GameObject food;

	public GameObject drink;

	public GameObject saw;

	public GameObject pickaxe;

	public GameObject sickle;

	public GameObject rake;

	public GameObject chair;

	public GameObject ladder;

	public GameObject lumber;

	public GameObject pushpull;

	public GameObject sphere;

	public GameObject cart;

	public GameObject paintbrush;

	public GameObject spear;

	[HideInInspector]
	public bool isMoving;

	[HideInInspector]
	public bool isLocked;

	[HideInInspector]
	public bool isGrounded;

	[HideInInspector]
	public bool isSpearfishing;

	private Coroutine coroutineLock;

	private Vector3 newVelocity;

	private bool isFacing;

	private bool isRunning;

	private float pushpullTime;

	private bool carryItem;

	private bool allowedInput = true;

	private Vector3 inputVec;

	private float inputHorizontal;

	private float inputVertical;

	private float inputHorizontal2;

	private float inputVertical2;

	private bool inputFacing;

	private bool inputRun;

	[Header("Movement")]
	public float rotationSpeed = 10f;

	public float runSpeed = 8f;

	public float walkSpeed = 4f;

	public float spearfishingSpeed = 1.25f;

	public float crawlSpeed = 1f;

	[Header("Navigation")]
	public bool useNavMeshNavigation;

	[HideInInspector]
	public CrafterNavigation crafterNavigation;

	[HideInInspector]
	public bool navMeshNavigation;

	[HideInInspector]
	public bool navMeshRun;

	private void Awake()
	{
		animator = GetComponentInChildren<Animator>();
		if ((bool)animator)
		{
			animator.gameObject.AddComponent<CrafterAnimatorController>();
			animator.GetComponent<CrafterAnimatorController>().crafterController = this;
			animator.updateMode = AnimatorUpdateMode.AnimatePhysics;
			animator.cullingMode = AnimatorCullingMode.CullUpdateTransforms;
			animator.SetLayerWeight(1, 1f);
			animator.SetLayerWeight(2, 0f);
		}
		rb = GetComponent<Rigidbody>();
		guiControls = GetComponent<GUIControls>();
		showItem = GetComponent<CrafterShowItem>();
		if (useNavMeshNavigation)
		{
			gameObject.AddComponent<CrafterNavigation>();
			crafterNavigation = GetComponent<CrafterNavigation>();
		}
		else
		{
			UnityEngine.Object.Destroy(GameObject.Find("Nav"));
		}
	}

	private void Start()
	{
		showItem.ItemShow("none", 0f);
		charState = CrafterState.Idle;
	}

	private void Inputs()
	{
		try
		{
			inputHorizontal = Input.GetAxisRaw("Horizontal");
			inputVertical = 0f - Input.GetAxisRaw("Vertical");
			inputHorizontal2 = Input.GetAxisRaw("Horizontal2");
			inputVertical2 = 0f - Input.GetAxisRaw("Vertical2");
			inputFacing = Input.GetButton("Aiming");
			inputRun = Input.GetButton("Fire3");
		}
		catch (Exception)
		{
			Debug.LogWarning("Inputs not found! Please see Readme file.");
		}
	}

	private void Update()
	{
		if (allowedInput && !navMeshNavigation)
		{
			Inputs();
		}
		if (inputFacing)
		{
			isFacing = true;
		}
		else
		{
			isFacing = false;
		}
		if (Input.GetKeyDown(KeyCode.T))
		{
			if (Time.timeScale != 1f)
			{
				Time.timeScale = 1f;
			}
			else
			{
				Time.timeScale = 0.15f;
			}
		}
		if (Input.GetKeyDown(KeyCode.P))
		{
			if (Time.timeScale != 1f)
			{
				Time.timeScale = 1f;
			}
			else
			{
				Time.timeScale = 0f;
			}
		}
		if (charState != CrafterState.PushPull)
		{
			CameraRelativeInput();
		}
		else
		{
			PushPull();
		}
		if (Input.GetKey(KeyCode.R))
		{
			gameObject.transform.position = new Vector3(0f, 0f, 0f);
		}
	}

	private void FixedUpdate()
	{
		CheckForGrounded();
		if (!isLocked)
		{
			if (charState == CrafterState.Climb || charState == CrafterState.PushPull || charState == CrafterState.Laydown || charState == CrafterState.Use)
			{
				animator.applyRootMotion = true;
				isMoving = false;
				rb.useGravity = false;
			}
			else
			{
				animator.applyRootMotion = false;
				rb.useGravity = true;
			}
		}
		animator.SetFloat("AnimationSpeed", animationSpeed);
	}

	private void LateUpdate()
	{
		if (inputRun)
		{
			if (charState != CrafterState.Box && charState != CrafterState.Cart && charState != CrafterState.Overhead && charState != CrafterState.PushPull && charState != CrafterState.Lumber && charState != CrafterState.Use)
			{
				isRunning = true;
				isFacing = false;
			}
		}
		else
		{
			isRunning = false;
		}
		if (!navMeshNavigation)
		{
			if (UpdateMovement() > 0f)
			{
				isMoving = true;
				animator.SetBool("Moving", value: true);
			}
			else
			{
				isMoving = false;
				animator.SetBool("Moving", value: false);
			}
			float x = transform.InverseTransformDirection(rb.velocity).x;
			float z = transform.InverseTransformDirection(rb.velocity).z;
			if (charState != CrafterState.PushPull)
			{
				animator.SetFloat("Velocity X", x / runSpeed);
				animator.SetFloat("Velocity Y", z / runSpeed);
			}
		}
	}

	private float UpdateMovement()
	{
		Vector3 vector = inputVec;
		if (vector.magnitude > 1f)
		{
			vector.Normalize();
		}
		if (!isLocked && charState != CrafterState.PushPull && charState != CrafterState.Laydown && charState != CrafterState.Crawl)
		{
			if (isRunning)
			{
				newVelocity = vector * runSpeed;
			}
			else if (isSpearfishing)
			{
				newVelocity = vector * spearfishingSpeed;
			}
			else
			{
				newVelocity = vector * walkSpeed;
			}
		}
		else if (charState == CrafterState.Crawl)
		{
			newVelocity = vector * crawlSpeed;
		}
		if (isFacing && charState != CrafterState.Box && charState != CrafterState.Lumber && charState != CrafterState.Overhead)
		{
			Facing();
		}
		else if (!isLocked && charState != CrafterState.PushPull && charState != CrafterState.Laydown && charState != CrafterState.Use)
		{
			RotateTowardsMovementDir();
		}
		newVelocity.y = rb.velocity.y;
		rb.velocity = newVelocity;
		return inputVec.magnitude;
	}

	private void CheckForGrounded()
	{
		float num = 0.45f;
		Vector3 vector = new Vector3(0f, 0.4f, 0f);
		if (Physics.Raycast(transform.position + vector, -Vector3.up, out var hitInfo, 100f))
		{
			if (hitInfo.distance < num)
			{
				isGrounded = true;
			}
			else
			{
				isGrounded = false;
			}
		}
	}

	private void CameraRelativeInput()
	{
		Vector3 vector = Camera.main.transform.TransformDirection(Vector3.forward);
		vector.y = 0f;
		vector = vector.normalized;
		Vector3 vector2 = new Vector3(vector.z, 0f, 0f - vector.x);
		inputVec = inputHorizontal * vector2 + (0f - inputVertical) * vector;
	}

	private void PushPull()
	{
		if (inputHorizontal == 0f && inputVertical == 0f)
		{
			pushpullTime = 0f;
		}
		if (inputHorizontal != 0f)
		{
			inputVertical = 0f;
		}
		if (inputVertical != 0f)
		{
			inputHorizontal = 0f;
		}
		pushpullTime += 0.5f * Time.deltaTime;
		float value = Mathf.Lerp(0f, inputHorizontal, pushpullTime);
		float value2 = Mathf.Lerp(0f, inputVertical, pushpullTime);
		animator.SetFloat("Velocity X", value);
		animator.SetFloat("Velocity Y", value2);
	}

	private void RotateTowardsMovementDir()
	{
		if (inputVec != Vector3.zero)
		{
			transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(inputVec), Time.deltaTime * rotationSpeed);
		}
	}

	private void Facing()
	{
		for (int i = 0; i < Input.GetJoystickNames().Length; i++)
		{
			if ((double)Mathf.Abs(inputHorizontal2) > 0.1 || (double)Mathf.Abs(inputVertical2) < -0.1)
			{
				Vector3 normalized = new Vector3(inputHorizontal2, 0f, 0f - inputVertical2).normalized;
				Quaternion rotation = Quaternion.LookRotation(normalized);
				transform.rotation = rotation;
			}
		}
		if (Input.GetJoystickNames().Length == 0)
		{
			Plane plane = new Plane(Vector3.up, transform.position);
			Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
			Vector3 vector = new Vector3(0f, 0f, 0f);
			if (plane.Raycast(ray, out var enter))
			{
				vector = ray.GetPoint(enter);
			}
			vector = new Vector3(vector.x, transform.position.y, vector.z);
			Quaternion rotation2 = Quaternion.LookRotation(-(transform.position - vector));
			transform.rotation = rotation2;
		}
	}

	public void LockMovement(float locktime)
	{
		if (coroutineLock != null)
		{
			StopCoroutine(coroutineLock);
		}
		coroutineLock = StartCoroutine(_LockMovement(locktime));
	}

	private IEnumerator _LockMovement(float locktime)
	{
		allowedInput = false;
		isLocked = true;
		animator.applyRootMotion = true;
		if (locktime != -1f)
		{
			yield return new WaitForSeconds(locktime);
			isLocked = false;
			animator.applyRootMotion = false;
			allowedInput = true;
		}
	}

	public void ChangeCharacterState(float waitTime, CrafterState state)
	{
		StartCoroutine(_ChangeCharacterState(waitTime, state));
	}

	private IEnumerator _ChangeCharacterState(float waitTime, CrafterState state)
	{
		yield return new WaitForSeconds(waitTime);
		charState = state;
	}

	public void TriggerAnimation(string trigger)
	{
		Debug.Log("TriggerAnimation: " + ((CrafterAnimatorTriggers)Enum.Parse(typeof(CrafterAnimatorTriggers), trigger)/*cast due to constrained. prefix*/).ToString() + " - " + (int)(CrafterAnimatorTriggers)Enum.Parse(typeof(CrafterAnimatorTriggers), trigger));
		animator.SetInteger("Action", (int)(CrafterAnimatorTriggers)Enum.Parse(typeof(CrafterAnimatorTriggers), trigger));
		animator.SetTrigger("Trigger");
	}

	public void RightHandBlend(bool use)
	{
		StartCoroutine(_RightHandBlend(use));
	}

	private IEnumerator _RightHandBlend(bool use)
	{
		if (use)
		{
			float counter = 0f;
			while (counter < 1f)
			{
				counter += 0.05f;
				yield return new WaitForEndOfFrame();
				animator.SetLayerWeight(3, counter);
			}
			animator.SetLayerWeight(3, 1f);
		}
		else
		{
			float counter = 1f;
			while (counter > 0f)
			{
				counter -= 0.05f;
				yield return new WaitForEndOfFrame();
				animator.SetLayerWeight(3, counter);
			}
			animator.SetLayerWeight(3, 0f);
		}
	}

	private IEnumerator _RightHandBlendOff(float time)
	{
		yield return new WaitForSeconds(time);
		StartCoroutine(_RightHandBlend(use: false));
	}

	private IEnumerator _RightArmBlendOff(float time)
	{
		if (carryItem)
		{
			yield return new WaitForSeconds(time);
			StartCoroutine(_RightArmBlend(use: false));
		}
	}

	public void RightArmBlend(bool use)
	{
		StartCoroutine(_RightArmBlend(use));
	}

	private IEnumerator _RightArmBlend(bool use)
	{
		if (use)
		{
			float counter = 0f;
			while (counter < 1f)
			{
				counter += 0.05f;
				yield return new WaitForEndOfFrame();
				animator.SetLayerWeight(2, counter);
			}
			animator.SetLayerWeight(2, 1f);
			carryItem = true;
		}
		else
		{
			float counter = 1f;
			while (counter > 0f)
			{
				counter -= 0.05f;
				yield return new WaitForEndOfFrame();
				animator.SetLayerWeight(2, counter);
			}
			animator.SetLayerWeight(2, 0f);
			carryItem = false;
		}
	}

	public void CarryItem(bool carry)
	{
		if (carry)
		{
			carryItem = true;
			RightArmBlend(use: true);
		}
		else
		{
			carryItem = false;
			RightArmBlend(use: false);
		}
	}

	public void BlendOff(float time)
	{
		guiControls.ResetCarry();
		StartCoroutine(_RightArmBlendOff(time));
		StartCoroutine(_RightHandBlendOff(time));
	}
}
