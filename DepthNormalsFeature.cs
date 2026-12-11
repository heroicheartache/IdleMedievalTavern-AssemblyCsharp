using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class DepthNormalsFeature : ScriptableRendererFeature
{
	private class RenderPass : ScriptableRenderPass
	{
		private Material material;

		private RenderTargetHandle destinationHandle;

		private List<ShaderTagId> shaderTags;

		private FilteringSettings filteringSettings;

		public RenderPass(Material material)
		{
			this.material = material;
			shaderTags = new List<ShaderTagId>
			{
				new ShaderTagId("DepthOnly")
			};
			filteringSettings = new FilteringSettings(RenderQueueRange.opaque);
			destinationHandle.Init("_DepthNormalsTexture");
		}

		public override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
		{
			cmd.GetTemporaryRT(destinationHandle.id, cameraTextureDescriptor, FilterMode.Point);
			ConfigureTarget(destinationHandle.Identifier());
			ConfigureClear(ClearFlag.All, Color.black);
		}

		public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			DrawingSettings drawingSettings = CreateDrawingSettings(shaderTags, ref renderingData, renderingData.cameraData.defaultOpaqueSortFlags);
			drawingSettings.overrideMaterial = material;
			context.DrawRenderers(renderingData.cullResults, ref drawingSettings, ref filteringSettings);
		}

		public override void FrameCleanup(CommandBuffer cmd)
		{
			cmd.ReleaseTemporaryRT(destinationHandle.id);
		}
	}

	private RenderPass renderPass;

	public override void Create()
	{
		Material material = CoreUtils.CreateEngineMaterial("Hidden/Internal-DepthNormalsTexture");
		renderPass = new RenderPass(material);
		renderPass.renderPassEvent = RenderPassEvent.AfterRenderingPrePasses;
	}

	public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
	{
		renderer.EnqueuePass(renderPass);
	}
}
