using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Common
{
    public abstract class AuditableEntity:BaseEntity
    {
        public DateTime CreatedTimeUtc { set; get; }
        public DateTime? LastUpdatedAtUtc { set; get; }
        public string CreatdBy { set; get; } = string.Empty;
        public string? LastUpdatedBy { set; get; }

        protected AuditableEntity(Guid Id):base(Id)
        { }
        protected AuditableEntity()
        {
        }
    }
}
