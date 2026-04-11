using MediatR;

namespace SwiftCart.Application.Features.Contact.ContactPage
{
    public class ContactPageHandler : IRequestHandler<ContactPageQuery, Unit>
    {
        public Task<Unit> Handle(ContactPageQuery request, CancellationToken cancellationToken)
        {
            return Task.FromResult(Unit.Value);
        }
    }
}
