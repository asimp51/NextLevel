using Abp.EntityHistory;
using GRC.Authorization.Users;
using System.Collections.Generic;
using System;
using GRC.Auditing.Dto;

namespace GRC.Auditing
{
    /// <summary>
    /// A helper class to store an <see cref="EntityChange"/> and a <see cref="User"/> object.
    /// </summary>
    public class EntityChangeAndUser
    {
        public EntityChange EntityChange { get; set; }

        public User User { get; set; }
        public  List<EntityPropertyChangeDto> EntityPropertyChange { get; set; }
     }
}