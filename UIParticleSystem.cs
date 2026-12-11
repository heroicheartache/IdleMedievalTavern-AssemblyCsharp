using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasRenderer), typeof(ParticleSystem))]
public class UIParticleSystem : MaskableGraphic
{
	public Texture ParticleImage;

	public UIParticlesSortMode SortMode;

	public UIParticleSystemRenderMode RenderMode;

	public float SpeedScale;

	public float LengthScale = 1f;

	public Vector3 Pivot = Vector3.zero;

	public bool ScaleShapeByRectTransform;

	public bool UpdateMaterialDirty;

	private bool _initialized;

	private RectTransform _rectTransform;

	private ParticleSystem _particleSystem;

	private ParticleSystemRenderer _particleSystemRenderer;

	private ParticleSystem.MainModule _main;

	private ParticleSystem.TextureSheetAnimationModule _textureSheetAnimation;

	private ParticleSystem.ShapeModule _shape;

	private ParticleSystem.Particle[] _particles;

	private float[] _particlesLifeProgress;

	private float[] _particleElapsedLifetime;

	private Vector3[] _quadCorners = new Vector3[4]
	{
		new Vector3(-0.5f, -0.5f, 0f),
		new Vector3(-0.5f, 0.5f, 0f),
		new Vector3(0.5f, 0.5f, 0f),
		new Vector3(0.5f, -0.5f, 0f)
	};

	private Vector2[] _simpleUV = new Vector2[4]
	{
		new Vector2(0f, 0f),
		new Vector2(0f, 1f),
		new Vector2(1f, 1f),
		new Vector2(1f, 0f)
	};

	public override Texture mainTexture => ParticleImage;

	protected void Initialize()
	{
		if (!_initialized)
		{
			_initialized = true;
			_rectTransform = GetComponent<RectTransform>();
			_particleSystem = GetComponent<ParticleSystem>();
			_main = _particleSystem.main;
			_textureSheetAnimation = _particleSystem.textureSheetAnimation;
			_shape = _particleSystem.shape;
			_particleSystemRenderer = GetComponent<ParticleSystemRenderer>();
			_particleSystemRenderer.enabled = false;
			_particleSystemRenderer.material = null;
			int maxParticles = _main.maxParticles;
			_particles = new ParticleSystem.Particle[maxParticles];
			_particlesLifeProgress = new float[maxParticles];
			_particleElapsedLifetime = new float[maxParticles];
		}
	}

	protected override void Awake()
	{
		base.Awake();
		Initialize();
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		ScaleShape();
	}

	protected override void OnPopulateMesh(VertexHelper vh)
	{
		vh.Clear();
		int particles = _particleSystem.GetParticles(_particles);
		for (int i = 0; i < particles; i++)
		{
			_particlesLifeProgress[i] = 1f - _particles[i].remainingLifetime / _particles[i].startLifetime;
			_particleElapsedLifetime[i] = _particles[i].startLifetime - _particles[i].remainingLifetime;
		}
		switch (SortMode)
		{
		case UIParticlesSortMode.OldestInFront:
			Array.Sort(_particleElapsedLifetime, _particles, 0, particles, Comparer<float>.Default);
			Array.Reverse(_particles, 0, particles);
			break;
		case UIParticlesSortMode.YoungestInFront:
			Array.Sort(_particleElapsedLifetime, _particles, 0, particles, Comparer<float>.Default);
			break;
		}
		int num = 1;
		Vector2 vector = Vector2.one;
		if (_textureSheetAnimation.enabled)
		{
			num = _textureSheetAnimation.numTilesX * _textureSheetAnimation.numTilesY;
			vector = new Vector2(1f / (float)_textureSheetAnimation.numTilesX, 1f / (float)_textureSheetAnimation.numTilesY);
		}
		Vector4 uvRect = default;
		for (int j = 0; j < particles; j++)
		{
			ParticleSystem.Particle particle = _particles[j];
			Vector3 vector2 = _main.simulationSpace switch
			{
				ParticleSystemSimulationSpace.World => _rectTransform.InverseTransformPoint(particle.position), 
				ParticleSystemSimulationSpace.Local => particle.position, 
				ParticleSystemSimulationSpace.Custom => (!(_main.customSimulationSpace != null)) ? particle.position : _rectTransform.InverseTransformPoint(_main.customSimulationSpace.TransformPoint(particle.position)), 
				_ => particle.position, 
			};
			Color color = particle.GetCurrentColor(_particleSystem) * this.color;
			Vector3 a = particle.GetCurrentSize3D(_particleSystem);
			Vector2[] array = null;
			if (_textureSheetAnimation.enabled)
			{
				float num2 = _textureSheetAnimation.frameOverTime.Evaluate(_particlesLifeProgress[j]);
				num2 = Mathf.Repeat(num2 * (float)_textureSheetAnimation.cycleCount, 1f);
				int num3 = 0;
				switch (_textureSheetAnimation.animation)
				{
				case ParticleSystemAnimationType.WholeSheet:
					num3 = Mathf.FloorToInt(num2 * (float)num);
					break;
				case ParticleSystemAnimationType.SingleRow:
					num3 = Mathf.FloorToInt(num2 * (float)_textureSheetAnimation.numTilesX);
					num3 += _textureSheetAnimation.rowIndex * _textureSheetAnimation.numTilesX;
					break;
				}
				num3 %= num;
				uvRect.x = (float)(num3 % _textureSheetAnimation.numTilesX) * vector.x;
				uvRect.y = 1f - (float)Mathf.FloorToInt(num3 / _textureSheetAnimation.numTilesX) * vector.y;
				uvRect.z = uvRect.x + vector.x;
				uvRect.w = uvRect.y - vector.y;
				array = RectToUVFlipV(uvRect);
			}
			else
			{
				array = _simpleUV;
			}
			Quaternion quaternion;
			switch (RenderMode)
			{
			case UIParticleSystemRenderMode.Billboard:
				quaternion = Quaternion.AngleAxis(particle.rotation, Vector3.forward);
				break;
			case UIParticleSystemRenderMode.StretchedBillboard:
			{
				quaternion = Quaternion.LookRotation(Vector3.forward, particle.totalVelocity);
				float magnitude = particle.totalVelocity.magnitude;
				a = Vector3.Scale(a, new Vector3(LengthScale + magnitude * SpeedScale, 1f, 1f));
				quaternion *= Quaternion.AngleAxis(90f, Vector3.forward);
				break;
			}
			default:
				quaternion = Quaternion.AngleAxis(particle.rotation, Vector3.forward);
				break;
			}
			UIVertex[] array2 = new UIVertex[4];
			for (int k = 0; k < 4; k++)
			{
				Vector3 vector3 = Vector3.Scale(a, _quadCorners[k] + Pivot);
				Vector3 position = quaternion * vector3 + vector2;
				position.z = 0f;
				array2[k] = default;
				array2[k].color = color;
				array2[k].uv0 = array[k];
				array2[k].position = position;
			}
			vh.AddUIVertexQuad(array2);
		}
	}

	protected void Update()
	{
		SetVerticesDirty();
		if (UpdateMaterialDirty)
		{
			SetMaterialDirty();
		}
	}

	protected override void OnRectTransformDimensionsChange()
	{
		Initialize();
		base.OnRectTransformDimensionsChange();
		ScaleShape();
	}

	protected void ScaleShape()
	{
		if (ScaleShapeByRectTransform)
		{
			Rect rect = _rectTransform.rect;
			Vector3 vector = Quaternion.Euler(_shape.rotation) * new Vector3(rect.width, rect.height, 0f);
			vector = new Vector3(Mathf.Abs(vector.x), Mathf.Abs(vector.y), Mathf.Abs(vector.z));
			_shape.scale = vector;
		}
	}

	private Vector2[] RectToUV(Vector4 uvRect)
	{
		return new Vector2[4]
		{
			new Vector2(uvRect.x, uvRect.y),
			new Vector2(uvRect.x, uvRect.w),
			new Vector2(uvRect.z, uvRect.w),
			new Vector2(uvRect.z, uvRect.y)
		};
	}

	private Vector2[] RectToUVFlipV(Vector4 uvRect)
	{
		return new Vector2[4]
		{
			new Vector2(uvRect.x, uvRect.w),
			new Vector2(uvRect.x, uvRect.y),
			new Vector2(uvRect.z, uvRect.y),
			new Vector2(uvRect.z, uvRect.w)
		};
	}
}
