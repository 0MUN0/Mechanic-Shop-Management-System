namespace Domain.Common
{
    public abstract class BaseEntity
    {
        public Guid Id { set; get; }
        protected BaseEntity(Guid Id) { this.Id = Id == Guid.Empty ? Guid.NewGuid():Id; }
        protected BaseEntity() { this.Id = Guid.NewGuid(); }

        List<DomainEvent> _domainEvents = [];
        
        public void AddDomainEvent(DomainEvent domainEvent)
        {
            _domainEvents.Add(domainEvent);
        }
        public void RemoveDomainEvent(DomainEvent domainEvent)
        {
            _domainEvents.Remove(domainEvent);
        }
        public void ClearDomainEvents()
        {
            _domainEvents.Clear();
        }
    }
}
