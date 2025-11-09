using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Main.Services.Models
{
    public class JsTreeNode
    {
        public string text { get; set; }
        public string href { get; set; }
        public string value { get; set; }
        public string Name { get; set; }
        public string id { get; set; }
        public string icon { get; set; }
        public string selectedIcon { get; set; }
    

        //public string icon { get; set; }
        [JsonIgnore]
        public List<JsTreeNode> children { get; set; } = new();

        [JsonPropertyName("children")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public List<JsTreeNode> SerializationExtensions
        {
            get => children?.Count > 0 ? children : null;
            set => children = value ?? new();
        }
        public State state { get; set; }
        public string selected { get; set; }


        public JsTreeNode()
        {

            children = new List<JsTreeNode>();
            state = new State();
            state.selected = false;
            //state.disabled = false;

        }
        public JsTreeNode(string title)
            : this()
        {
            text = title;
        }

    }
    public class State
    {
        public bool selected { get; set; }
        public bool disabled { get; set; }
        public bool opened { get; set; }
    }
    public class tags
    {
        public int id { get; set; }
    }

    public static class JsTree_ExtensionMethods
    {
        public static string jsonString(this object _object)
        {
            return string.Empty; //new JavaScriptSerializer().Serialize(_object);
        }

        //public static JsTreeNode add_Node(this JsTree jsTree, string title)
        //{
        //    var newJsTreeNode = new JsTreeNode(title);
        //    jsTree.data.Add(newJsTreeNode);
        //    return newJsTreeNode;
        //}

        //public static List<JsTreeNode> add_Nodes(this JsTree jsTree, params string[] titles)
        //{
        //    var newJsTreeNodes = new List<JsTreeNode>();
        //    foreach (var title in titles)
        //        newJsTreeNodes.Add(jsTree.add_Node(title));
        //    return newJsTreeNodes;
        //}

        public static JsTreeNode add_Node(this JsTreeNode jsTreeNode, string title)
        {
            var newJsTreeNode = new JsTreeNode(title);
            jsTreeNode.children.Add(newJsTreeNode);
            return newJsTreeNode;
        }

        public static List<JsTreeNode> add_Nodes(this JsTreeNode jsTreeNode, params string[] titles)
        {
            var newJsTreeNodes = new List<JsTreeNode>();
            foreach (var title in titles)
                newJsTreeNodes.Add(jsTreeNode.add_Node(title));
            return newJsTreeNodes;
        }
    }
}
