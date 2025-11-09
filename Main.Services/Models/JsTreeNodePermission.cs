using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Main.Services.Models
{
    public class JsTreeNodePermission
    {
        public string text { get; set; }
        public string href { get; set; }
        public string value { get; set; }
        public string Name { get; set; }
        public Guid id { get; set; }
        public string icon { get; set; }
        public string selectedIcon { get; set; }


        //public string icon { get; set; }
        [JsonIgnore]
        public List<JsTreeNodePermission> children { get; set; } = new();

        [JsonPropertyName("children")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public List<JsTreeNodePermission> SerializationExtensions
        {
            get => children?.Count > 0 ? children : null;
            set => children = value ?? new();
        }
        public StatePermission state { get; set; }
        public string selected { get; set; }


        public JsTreeNodePermission()
        {

            children = new List<JsTreeNodePermission>();
            state = new StatePermission();
            state.selected = false;
            //state.disabled = false;

        }
        public JsTreeNodePermission(string title)
            : this()
        {
            text = title;
        }

    }
    public class StatePermission
    {
        public bool selected { get; set; }
        public bool disabled { get; set; }
        public bool opened { get; set; }
    }
    public class tagsPermission
    {
        public int id { get; set; }
    }

    public static class JsTreePermission_ExtensionMethods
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

        public static JsTreeNodePermission add_Node(this JsTreeNodePermission jsTreeNode, string title)
        {
            var newJsTreeNode = new JsTreeNodePermission(title);
            jsTreeNode.children.Add(newJsTreeNode);
            return newJsTreeNode;
        }

        public static List<JsTreeNodePermission> add_Nodes(this JsTreeNodePermission jsTreeNode, params string[] titles)
        {
            var newJsTreeNodes = new List<JsTreeNodePermission>();
            foreach (var title in titles)
                newJsTreeNodes.Add(jsTreeNode.add_Node(title));
            return newJsTreeNodes;
        }
    }
}
