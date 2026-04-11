using MediatR;

namespace SwiftCart.Application.Features.About.AboutPage
{
    public class AboutPageHandler : IRequestHandler<AboutPageQuery, Unit>
    {
        public Task<Unit> Handle(AboutPageQuery request, CancellationToken cancellationToken)
        {
            return Task.FromResult(Unit.Value);
        }
    }
}
