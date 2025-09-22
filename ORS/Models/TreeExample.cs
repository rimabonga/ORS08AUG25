using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Web.UI.WebControls;


namespace ORS.Models
{
    
    public class    MenuDataSource : HierarchicalDataSourceControl, IHierarchicalDataSource
    {
        private MenuDataSourceView view = null;

        public MenuDataSource() : base() { }

        protected override HierarchicalDataSourceView GetHierarchicalView(string viewNode)
        {
            view = new MenuDataSourceView(viewNode);
            return view;
        }
    }
    public class MenuDataSourceView : HierarchicalDataSourceView
    {
        private string _viewNode;

        public MenuDataSourceView(string viewNode)
        {
            
            
            if (viewNode == null)
            {
                _viewNode =  "0";
            }
            else
            {
                _viewNode = viewNode;
            }
        }

        // Starting with the rootNode, recursively build a list of
        // Menu nodes, create MenuHierarchyData
        // objects, add them all to the MenuHierarchicalEnumerable,
        // and return the list.
        public override IHierarchicalEnumerable Select()
        {
            int parentNode = Convert.ToInt32(_viewNode);

            MenuHierarchicalEnumerable menuHE = new MenuHierarchicalEnumerable();

            foreach (wzMenu menu in ORSDataProvider.GetMenus(parentNode))
            {
                menuHE.Add(new MenuHierarchyData(menu));
            }
            return menuHE;

        }
    }
    // A collection of MenuHierarchyData objects
    public class MenuHierarchicalEnumerable : ArrayList, IHierarchicalEnumerable
    {
        public MenuHierarchicalEnumerable() : base()
        {
        }

        public IHierarchyData GetHierarchyData(object enumeratedItem)
        {
            return enumeratedItem as IHierarchyData;
        }
    }

    public class MenuHierarchyData : IHierarchyData
    {
        private wzMenu MenuObject = null;

        public MenuHierarchyData(wzMenu obj)
        {
            MenuObject = obj;
        }

        public override string ToString()
        {
            return MenuObject.MenuText;
        }
        // IHierarchyData implementation.
        public bool HasChildren
        {
            get
            {

                return (ORSDataProvider.MenuHasChildren(MenuObject.MenuID));

            }
        }
        // DirectoryInfo returns the OriginalPath, while FileInfo returns
        // a fully qualified path.
        public string Path
        {
            get
            {
                return MenuObject.ToString();
            }
        }
        public object Item
        {
            get
            {
                return MenuObject;
            }
        }
        public string Type
        {
            get
            {
                return MenuObject.MenuType;
            }
        }
        public IHierarchicalEnumerable GetChildren()
        {
            MenuHierarchicalEnumerable children =
                new MenuHierarchicalEnumerable();

            if (MenuObject.MenuType == "Menu" || MenuObject.MenuType == "Submenu")
            {

                foreach (wzMenu menu in ORSDataProvider.GetMenus(MenuObject.MenuID))
                {
                    children.Add(new MenuHierarchyData(menu));
                }
            }
            return children;
        }

        public IHierarchyData GetParent()
        {

                
                return new MenuHierarchyData(ORSDataProvider.GetMenu(MenuObject.ParentMenuID));

        }
    }
}