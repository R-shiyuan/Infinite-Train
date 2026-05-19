using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace NodeCanvas.Tasks.Actions
{
    [Category("Story")]
    [Description("触发 StoryManager 中的剧情节点")]
    public class CallStoryNode : ActionTask
    {
        [RequiredField]
        public BBParameter<StoryNode> storyNode;

        protected override void OnExecute()
        {
            if (StoryManager.Instance != null && storyNode.value != null)
            {
                StoryManager.Instance.TriggerNode(storyNode.value);
                EndAction(true);
            }
            else
            {
                Debug.LogError("StoryManager 或 StoryNode 为空");
                EndAction(false);
            }
        }
    }
}