using System;
using System.Diagnostics;
using UnityEngine;

namespace JH.DataBinding
{
  [DebuggerDisplay("View({name}) : {DataSource}")]
  public class View : MonoBehaviour
  {
#if UNITY_EDITOR
    [DataSourceType]
    public SerializableType dataSourceType;
#endif // UNITY_EDITOR

    public ComponentPropertyBinding[] componentPropertyBindings =
      Array.Empty<ComponentPropertyBinding>();

    public ContainerPropertyBinding[] containerPropertyBindings =
      Array.Empty<ContainerPropertyBinding>();

    private INotifyDataSourceDataChanged dataSource;

    public virtual void OnEnable()
    {
      BindBindingDataSources(dataSource);
      UpdateBindings();
    }

    public virtual void OnDestroy()
    {
      if (DataSource != null)
      {
        DataSource = null;
      }
    }

    public INotifyDataSourceDataChanged DataSource
    {
      get
      {
        // return local data source if available

        if (dataSource != null)
        {
          return dataSource;
        }

        // walk up the hierarchy if no local data source is available

        var parent = transform.parent;

        if (parent != null)
        {
          var parentViewBehaviour = parent.GetComponent<View>();

          if (parentViewBehaviour != null)
          {
            return parentViewBehaviour.DataSource;
          }
        }

        return null;
      }
      set
      {
        if (dataSource == value)
        {
          return;
        }

        var oldDataSource = DataSource;

        if (oldDataSource != null)
        {
          oldDataSource.DataSourceDataChanged -= HandleDataSourceDataChanged;
        }

        dataSource = value;
        BindBindingDataSources(dataSource);

        var newDataSource = DataSource;

        if (newDataSource != null)
        {
          newDataSource.DataSourceDataChanged += HandleDataSourceDataChanged;
        }

        UpdateBindings();
      }
    }

    private void HandleDataSourceDataChanged()
    {
      UpdateBindings();
    }

    private void BindBindingDataSources(object bindingDataSource)
    {
      foreach (var binding in componentPropertyBindings)
      {
        binding.DataSource = bindingDataSource;
      }

      foreach (var binding in containerPropertyBindings)
      {
        binding.DataSource = bindingDataSource;
      }
    }

    private void UpdateBindings()
    {
      foreach (var binding in componentPropertyBindings)
      {
        binding.UpdateBinding();
      }

      foreach (var binding in containerPropertyBindings)
      {
        binding.UpdateBinding();
      }
    }
  }
}
