using GRC.MRM.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace GRC.MRM
{
    public class TodoListDepartmentUserCompanyDto
    {
        public List<TodoListDepartmentDto>  Deparment { get; set; }
        public List<TodolistUserLookupTableDto> User { get; set; }
    }
}
