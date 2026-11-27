using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Globalization;

namespace Nikki.Utils
{
    public class ExpandableListConverter<T> : ExpandableObjectConverter
    {
        public override bool GetPropertiesSupported(ITypeDescriptorContext context) => true;

        public override PropertyDescriptorCollection GetProperties(ITypeDescriptorContext context, object value, Attribute[] attributes)
        {
            var list = value as IList<T>;
            var props = new List<PropertyDescriptor>();

            //foreach (var item in base.GetProperties(context, value, attributes))
            //{
            //    props.Add((PropertyDescriptor)item);
            //}

            if (list != null)
            {
                for (int i = 0; i < list.Count; i++)
                {
                    props.Add(new ListItemPropertyDescriptor((IList)list, i));
                }
                props.Add(new ListCountPropertyDescriptor((IList)list));
            }

            return new PropertyDescriptorCollection(props.ToArray());
        }

        public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
            => destinationType == typeof(string) || base.CanConvertTo(context, destinationType);

        public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
        {
            if (destinationType == typeof(string))
                return $"Collection ({((IList<T>)value)?.Count ?? 0} items)";
            return base.ConvertTo(context, culture, value, destinationType);
        }
    }

    public class ListItemPropertyDescriptor : PropertyDescriptor
    {
        private readonly IList _list;
        private readonly int _index;

        public ListItemPropertyDescriptor(IList list, int index)
            : base($"[{index:000}]", null)
        {
            _list = list;
            _index = index;
        }

        public override Type ComponentType => _list.GetType();
        public override bool IsReadOnly => false;
        public override Type PropertyType => _index < _list.Count ? (_list[_index]?.GetType() ?? typeof(object)) : null;

        public override bool CanResetValue(object component) => false;
        public override object GetValue(object component) => _index < _list.Count ? _list[_index] : null;
        public override void ResetValue(object component) { }
        public override void SetValue(object component, object value) {
            try {
                if (_index < _list.Count) _list[_index] = value;
            } catch {
            }
        }
        public override bool ShouldSerializeValue(object component) => true;
    }


    public class ListCountPropertyDescriptor : PropertyDescriptor {
        private readonly IList _list;

        public ListCountPropertyDescriptor(IList list)
            : base("Count", null) {
            _list = list;
        }

        public override Type ComponentType => _list.GetType();
        public override bool IsReadOnly => false;
        public override Type PropertyType => typeof(int);

        public override bool CanResetValue(object component) => false;
        public override object GetValue(object component) => _list.Count;
        public override void ResetValue(object component) { }
        public override void SetValue(object component, object value) { 
            if (value is int) {
                int newCount = (int)value;
                if (newCount < 0) throw new ArgumentOutOfRangeException(nameof(value), "Count cannot be negative.");
                while (_list.Count < newCount) {
                    _list.Add(Activator.CreateInstance(_list.GetType().GetGenericArguments()[0]));
                }
                while (_list.Count > newCount) {
                    _list.RemoveAt(_list.Count - 1);
                }
            }
        }
        public override bool ShouldSerializeValue(object component) => false;
    }

    //public class CallbackCollectionEditor<T> : CollectionEditor {
    //    public CallbackCollectionEditor(Type type) : base(type) { }
    //}
}