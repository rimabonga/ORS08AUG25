using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;

namespace ORS.Models
{

	public class Genre : IHierarchyData
	{

		private int _genreId;
		private int _parentId;
		private string _nodeName;
		private string _itemName;
		private string _navigateUrl;
		private string _controllerName;
		private string _actionName;
		private bool _enabled;


		/// <summary>
		/// Unique identifier for the Genre
		/// </summary>
		public int GenreId
		{
			get { return _genreId; }
			set { _genreId = value; }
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
		/// Friendly description of the Genre
		/// </summary>
		public string NodeName
		{
			get { return _nodeName; }
			set { _nodeName = value; }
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
		/// <summary>
		/// Hide the default public constructor
		/// </summary>
		private Genre() { }

		/// <summary>
		/// Public constructor
		/// </summary>
		/// <param name="GenreId">Unique identifier for the Genre</param>
		/// <param name="parentId">Foreign key to the parent Genre</param>
		/// <param name="name">Friendly description of the Genre</param>
		public Genre(int genreId, int parentId, string name)
		{
			_genreId = genreId;
			_parentId = parentId;
			_nodeName = name;
			_itemName = genreId.ToString() + "_" + parentId.ToString();
		}

		public Genre(int genreId, int parentId, string name, string navigateUrl, bool enabled)
		{
			_genreId = genreId;
			_parentId = parentId;
			_nodeName = name;
			_itemName = genreId.ToString() + "_" + parentId.ToString();
			_navigateUrl = navigateUrl;
			_enabled = enabled;
		}

		public Genre(int genreId, int parentId, string name, string controllerName, string actionName, bool enabled)
		{
			_genreId = genreId;
			_parentId = parentId;
			_nodeName = name;
			_itemName = genreId.ToString() + "_" + parentId.ToString();
			_controllerName = controllerName;
			_actionName = actionName;
			_navigateUrl = controllerName + "\\" + actionName;
			_enabled = enabled;
		}

		#region IHierarchyData Members

		public IHierarchicalEnumerable GetChildren()
		{

			GenreCollection children = new GenreCollection();

			// Loop through your local data and find any children
			foreach (Genre genre in Common.GetGenreData())
			{
				if (genre.ParentId == this.GenreId)
				{
					children.Add(genre);
				}
			}

			return children;

		}

		public IHierarchyData GetParent()
		{

			// Loop through your local data and report back with the parent
			foreach (Genre genre in Common.GetGenreData())
			{
				if (genre.GenreId == this.ParentId)
					return genre;
			}

			return null;

		}

		public bool HasChildren
		{
			get
			{
				GenreCollection children = GetChildren() as GenreCollection;
				return children.Count > 0;
			}
		}

		public object Item
		{
			get { return this; }
		}

		public string Path
		{
			get { return this.GenreId.ToString(); }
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
    public class GenreDataSource : HierarchicalDataSourceControl, IHierarchicalDataSource
    {
        public GenreDataSource() : base() { }

        // Return a strongly typed view for the current data source control.
        private GenreDataSourceView view = null;
        protected override HierarchicalDataSourceView GetHierarchicalView(string viewPath)
        {
            if (null == view)
            {
                view = new GenreDataSourceView(viewPath);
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


    public class GenreDataSourceView : HierarchicalDataSourceView
    {

        private string _viewPath;
        public GenreDataSourceView(string viewPath)
        {
            _viewPath = viewPath;
        }

        public override IHierarchicalEnumerable Select()
        {
            GenreCollection collection = new GenreCollection();
            foreach (Genre genre in Common.GetGenreData())
            {
                if (genre.ParentId == 0)
                    collection.Add(genre);
            }

            return collection;
        }

    }


    public class GenreCollection : List<Genre>, IHierarchicalEnumerable
    {

        public GenreCollection() : base() { }

        #region IHierarchicalEnumerable Members

        public IHierarchyData GetHierarchyData(object enumeratedItem)
        {
            return enumeratedItem as IHierarchyData;
        }

        #endregion

    }


	public class Common
	{

		private static GenreCollection collection;

		private Common()
		{
		}

		/// <summary>
		/// Wraper around local data cache to retrieve just root categories from the collection
		/// </summary>
		/// <returns>GenreCollection containing just categories with a parentId of "root"</returns>
		public static GenreCollection GetRootCategories()
		{
			GenreCollection rootCategories = new GenreCollection();
			foreach (Genre genre in GetGenreData())
			{
				if (genre.ParentId == 0)
					rootCategories.Add(genre);
			}
			return rootCategories;
		}

		/// <summary>
		/// Method to generate sample data for examples
		/// </summary>
		/// <returns>GenreCollection containing computer store related categories.</returns>
		public static GenreCollection GetGenreData()
		{

			// Simulate going to the database or pulling from a local cache
			if (collection == null)
			{

				collection = new GenreCollection();
				collection.Add(new Genre(1, 0, "Recruiter Responsibility", "#",true));
				collection.Add(new Genre(2, 0, "Candidate Responsibility", "#", true));
				collection.Add(new Genre(3, 0, "Interviewer Responsibility", "#", true));
				collection.Add(new Genre(4, 0, "System Administrator Responsibility", "#", true));
				collection.Add(new Genre(5, 0, "Auditor Responsibility", "#", true));

				collection.Add(new Genre(10, 1, "Home", "#", true));
				collection.Add(new Genre(11, 1, "Vacancy Management", "#", true));
				collection.Add(new Genre(12, 1, "Application Management", "#", true));
				collection.Add(new Genre(13, 1, "Interview Management", "#", true));
				collection.Add(new Genre(14, 1, "Onboarding", "#", true));

				collection.Add(new Genre(20, 2, "Home", "#", true));
				collection.Add(new Genre(21, 2, "My Profile", "#", true));
				collection.Add(new Genre(22, 2, "My Notifications", "#", true));
				collection.Add(new Genre(23, 2, "My Applications", "#", true));

				collection.Add(new Genre(30, 3, "Home", "#", true));
				collection.Add(new Genre(31, 3, "Notifications", "#", true));
				collection.Add(new Genre(32, 3, "My Interviews", "#", true));
				collection.Add(new Genre(33, 3, "Interview Scoring", "#", true));
				collection.Add(new Genre(34, 3, "Interview Aggregate Reports", "#", true));

				collection.Add(new Genre(40, 4, "Home", "#", true));
				collection.Add(new Genre(41, 4, "Users", "#", true));
				collection.Add(new Genre(42, 4, "Roles", "#", true));
				collection.Add(new Genre(43, 4, "Menus", "#", true));

				collection.Add(new Genre(50, 5, "Home", "#", true));
				collection.Add(new Genre(51, 5, "Audit Trail", "#", true));
				collection.Add(new Genre(52, 5, "Setup", "#", true));
				

				collection.Add(new Genre(60, 11, "Vacancy Listing", "Vac\\", true));
				collection.Add(new Genre(61, 11, "New Vacancy", "Vac\\Create", true));
				collection.Add(new Genre(62, 11, "Vacancy Details", "Vac\\SelectVacancy\\Details", true));
				collection.Add(new Genre(63, 11, "Edit a Vacancy", "Vac\\SelectVacancy\\Edit", true));
				collection.Add(new Genre(64, 11, "Approve a Vacancy", "Vac\\SelectVacancy\\Approve", true));
				collection.Add(new Genre(65, 11, "Publish a Vacancy", "Vac\\SelectVacancy\\Publish", true));
				collection.Add(new Genre(66, 11, "Cancel a Vacancy", "Vac\\SelectVacancy\\Cancel", true));
				collection.Add(new Genre(67, 11, "Withdraw a Vacancy", "Vac\\SelectVacancy\\Withdraw", true));
				collection.Add(new Genre(68, 11, "Extend a Vacancy", "Vac\\SelectVacancy\\Extend", true));

				collection.Add(new Genre(70, 12, "Applications","Appn\\", true));
				collection.Add(new Genre(71, 12, "Shortlisting Applications", "Appn\\", true));
				collection.Add(new Genre(72, 12, "Shortlisted Applications", "Appn\\ShortlistedAppn\\", true));
	

			}

			return collection;

		}

	}


}