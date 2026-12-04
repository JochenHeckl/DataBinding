using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Reflection;

namespace JH.DataBinding
{
  public class DataSourceBase<DataSourceType> : INotifyDataSourceDataChanged
    where DataSourceType : DataSourceBase<DataSourceType>
  {
    public event Action DataSourceDataChanged = delegate { };

    public void NotifyChanges(Action<DataSourceType> applyChanges)
    {
      applyChanges((DataSourceType)this);
      DataSourceDataChanged();
    }

    public virtual void SetProperty<PropertyValueType>(
      Expression<Func<DataSourceType, PropertyValueType>> propertyExpression,
      PropertyValueType value
    )
    {
      PropertyInfo property = ValidateProperty(propertyExpression);

      var currentValue = (PropertyValueType)property.GetValue(this);

      if (EqualityComparer<PropertyValueType>.Default.Equals(currentValue, value))
      {
        return;
      }

      NotifyChanges(x =>
      {
        property.SetValue(x, value);
      });
    }

    // Review finding: removed commented-out overload stub.

    protected static PropertyInfo ValidateProperty<DataSourceType, PropertyValueType>(
      Expression<Func<DataSourceType, PropertyValueType>> propertyExpression
    )
    {
      if (
        propertyExpression.Body is not MemberExpression member
        || member.Member is not PropertyInfo property
        || member.Expression != propertyExpression.Parameters[0]
      )
      {
        throw new ArgumentException("Expression must select a direct property.");
      }

      if (property.SetMethod == null)
      {
        throw new ArgumentException($"Property '{property.Name}' has no setter.");
      }

      return property;
    }
  }
}
