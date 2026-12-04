using System;

namespace JH.DataBinding
{
  public interface INotifyDataSourceDataChanged
  {
    event Action DataSourceDataChanged;
  }
}
