using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;

namespace ORS.Models
{

	public class VMenu : IHierarchyData
	{

		private int _vmenuId;
		private int _parentId;
		private string _nodeName;
		private string _itemName;
		private string _navigateUrl;
		private string _controllerName;
		private string _actionName;
		private bool _enabled;
		private string _roleName;
		private bool _expanded;


		/// <summary>
		/// Unique identifier for the VMenu
		/// </summary>
		public int VMenuId
		{
			get { return _vmenuId; }
			set { _vmenuId = value; }
		}

		/// <summary>
		/// Foreign key to the parent Genre
		/// </summary>
		public int ParentId
		{
			get { return _parentId; }
			set { _parentId = value; }
		}

		/// <summary>
		/// Friendly description of the VMenu
		/// </summary>
		public string NodeName
		{
			get { return _nodeName; }
			set { _nodeName = value; }
		}

		public string RoleName
		{
			get { return _roleName; }
			set { _roleName = value; }
		}

		public string ItemName
		{
			get { return _itemName; }
			set { _itemName = value; }
		}

		public string NavigateUrl
		{
			get { return _navigateUrl; }
			set { _navigateUrl = value; }
		}

		public string ControllerName
		{
			get { return _controllerName; }
			set { _controllerName = value; }
		}

		public string ActionName
		{
			get { return _actionName; }
			set { _actionName = value; }
		}

		public bool Enabled
		{
			get { return _enabled; }
			set { _enabled = value; }
		}

		public bool Expanded
		{
			get { return _expanded; }
			set { _expanded = value; }
		}
		/// <summary>
		/// Hide the default public constructor
		/// </summary>
		private VMenu() { }

		/// <summary>
		/// Public constructor
		/// </summary>
		/// <param name="VMenuId">Unique identifier for the VMenu</param>
		/// <param name="parentId">Foreign key to the parent VMenu</param>
		/// <param name="name">Friendly description of the VMenu</param>
		public VMenu(int vmenuId, int parentId, string name)
		{
			_vmenuId = vmenuId;
			_parentId = parentId;
			_nodeName = name;
			_itemName = vmenuId.ToString() + "_" + parentId.ToString();
		}

		public VMenu(int vmenuId, int parentId, string name, string navigateUrl, bool enabled)
		{
			_vmenuId = vmenuId;
			_parentId = parentId;
			_nodeName = name;
			_itemName = vmenuId.ToString() + "_" + parentId.ToString();
			_navigateUrl = navigateUrl;
			_enabled = enabled;
		}


		public VMenu(int vmenuId, int parentId, string name, string controllerName, string actionName, bool enabled)
		{
			_vmenuId = vmenuId;
			_parentId = parentId;
			_nodeName = name;
			_itemName = vmenuId.ToString() + "_" + parentId.ToString();
			_controllerName = controllerName;
			_actionName = actionName;
			_navigateUrl = controllerName + "\\" + actionName;
			_enabled = enabled;
			
		}



		#region IHierarchyData Members

		public IHierarchicalEnumerable GetChildren()
		{

			VMenuCollection children = new VMenuCollection();

			// Loop through your local data and find any children
			if (_roleName == null)
            {
				foreach (VMenu vmenu in VCommon.GetVMenuData())
				{
					if (vmenu.ParentId == this.VMenuId)
					{
						children.Add(vmenu);
					}
				}
			}
			else
            {
				foreach (VMenu vmenu in VCommon.GetVMenuData(_roleName))
				{
					if (vmenu.ParentId == this.VMenuId)
					{
						children.Add(vmenu);
					}
				}
			}
			

			return children;

		}

		public IHierarchyData GetParent()
		{

			// Loop through your local data and report back with the parent

			if (_roleName == null)
            {
				foreach (VMenu vmenu in VCommon.GetVMenuData())
				{
					if (vmenu.VMenuId == this.ParentId)
						return vmenu;
				}
			}
            else
            {
				foreach (VMenu vmenu in VCommon.GetVMenuData(_roleName))
				{
					if (vmenu.VMenuId == this.ParentId)
						return vmenu;
				}
			}
			

			return null;

		}

		public bool HasChildren
		{
			get
			{
				VMenuCollection children = GetChildren() as VMenuCollection;
				return children.Count > 0;
			}
		}

		public object Item
		{
			get { return this; }
		}

		public string Path
		{
			get { return this.VMenuId.ToString(); }
		}

		public string Type
		{
			get { return this.GetType().ToString(); }
		}

        #endregion

		public override string ToString()
		{
			return this.NodeName;
		}
		

    }



	[AspNetHostingPermission(SecurityAction.Demand, Level = AspNetHostingPermissionLevel.Minimal)]
    public class VMenuDataSource : HierarchicalDataSourceControl, IHierarchicalDataSource
    {
        public VMenuDataSource() : base() { }

        // Return a strongly typed view for the current data source control.
        private VMenuDataSourceView view = null;
        protected override HierarchicalDataSourceView GetHierarchicalView(string viewPath)
        {
            if (null == view)
            {
                view = new VMenuDataSourceView(viewPath);
            }
            return view;
        }

        // This can be used declaratively. To enable declarative use, 
        // override the default implementation of CreateControlCollection 
        // to return a ControlCollection that you can add to.
        protected override ControlCollection CreateControlCollection()
        {
            return new ControlCollection(this);
        }
    }


    public class VMenuDataSourceView : HierarchicalDataSourceView
    {

        private string _roleName;
        public VMenuDataSourceView(string roleName)
        {
            _roleName = roleName;
        }

        public override IHierarchicalEnumerable Select()
        {
            VMenuCollection collection = new VMenuCollection();
			if (_roleName == null)
            {
				foreach (VMenu vmenu in VCommon.GetVMenuData())
				{
					if (vmenu.ParentId == 0)
						collection.Add(vmenu);
				}
			}
			else
            {
				foreach (VMenu vmenu in VCommon.GetVMenuData(_roleName))
				{
					if (vmenu.ParentId == 0)
						collection.Add(vmenu);
				}
			}
            

            return collection;
        }

    }


    public class VMenuCollection : List<VMenu>, IHierarchicalEnumerable
    {

        public VMenuCollection() : base() { }

        #region IHierarchicalEnumerable Members

        public IHierarchyData GetHierarchyData(object enumeratedItem)
        {
            return enumeratedItem as IHierarchyData;
        }

        #endregion

    }


	public class VCommon
	{

		private static VMenuCollection collection;

		private VCommon()
		{
		}

		/// <summary>
		/// Wraper around local data cache to retrieve just root categories from the collection
		/// </summary>
		/// <returns>VMenuCollection containing just categories with a parentId of "root"</returns>
		/// 
		public static VMenuCollection GetRootCategories()
		{
			VMenuCollection rootCategories = new VMenuCollection();
			foreach (VMenu vmenu in GetVMenuData())
			{
				if (vmenu.ParentId == 0)
					rootCategories.Add(vmenu);
			}
			return rootCategories;
		}

		public static VMenuCollection GetRootCategories(string roleName)
		{
			VMenuCollection rootCategories = new VMenuCollection();
			foreach (VMenu vmenu in GetVMenuData(roleName))
			{
				if (vmenu.ParentId == 0)
					rootCategories.Add(vmenu);
			}
			return rootCategories;
		}

		public static VMenuCollection GetRootCategories(int roleID)
		{
			VMenuCollection rootCategories = new VMenuCollection();
			foreach (VMenu vmenu in GetVMenuData(roleID))
			{
				if (vmenu.ParentId == 0)
					rootCategories.Add(vmenu);
			}
			return rootCategories;
		}

		/// <summary>
		/// Method to generate sample data for examples
		/// </summary>
		/// <returns>VMenuCollection containing computer store related categories.</returns>
		public static VMenuCollection GetVMenuData()
		{

			// Simulate going to the database or pulling from a local cache
			if (collection == null)
			{

				collection = new VMenuCollection();
				
				BORDBEntities db = new BORDBEntities();

				var model = (from m in db.wzMenus
							select m).ToList();
				for (int i = 0; i < model.Count; i++)
                {
					wzMenu wzmenu = model[i];
					collection.Add(new VMenu(wzmenu.MenuID, wzmenu.ParentMenuID,wzmenu.MenuText, wzmenu.NavigationUrl, true));
                }
	

			}

			return collection;

		}

		public static VMenuCollection GetVMenuData(string roleName)
		{

			// Simulate going to the database or pulling from a local cache
			if (collection == null)
			{

				collection = new VMenuCollection();

				BORDBEntities db = new BORDBEntities();

				var model = (from m in db.wzMenus
							 from n in db.wzRoles
							 where n.MenuCode == m.MenuCode && n.RoleName == roleName
							 orderby m.MenuCode, m.ParentMenuID, m.ItemNumber
							 select m).ToList();
				for (int i = 0; i < model.Count; i++)
				{
					wzMenu wzmenu = model[i];
					collection.Add(new VMenu(wzmenu.MenuID, wzmenu.ParentMenuID, wzmenu.MenuText, wzmenu.NavigationUrl, true));
				}


			}

			return collection;

		}

		public static VMenuCollection GetVMenuData(int roleID)
		{

			// Simulate going to the database or pulling from a local cache
			if (collection == null)
			{

				collection = new VMenuCollection();

				BORDBEntities db = new BORDBEntities();

				var model = (from m in db.wzMenus
							 from n in db.wzRoles
							 
							 where n.MenuCode == m.MenuCode && n.RoleID == roleID
							 orderby m.MenuCode, m.ParentMenuID, m.ItemNumber
							 select m).ToList();
				for (int i = 0; i < model.Count; i++)
				{
					wzMenu wzmenu = model[i];
					collection.Add(new VMenu(wzmenu.MenuID, wzmenu.ParentMenuID, wzmenu.MenuText, wzmenu.NavigationUrl, true));
				}


			}

			return collection;

		}

	}


}