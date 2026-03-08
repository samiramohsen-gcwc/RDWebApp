using System;
using System.Collections.Generic;
using System.Text;

namespace Template.Dto
{
    public class SelectItemDto
    {
        public SelectItemDto()
        {
        }
        public SelectItemDto(object value, string displayText)
        {
            Value = value;
            DisplayText = displayText;
        }
        public object Value { get; set; }
        public string DisplayText { get; set; }
        public bool IsSelected { get; set; }
    }
}
