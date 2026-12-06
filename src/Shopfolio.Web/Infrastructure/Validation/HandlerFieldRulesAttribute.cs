namespace Shopfolio.Infrastructure.Validation;

/// <summary>
/// Marks a handler that decides field rules of its own after the binding's (a list's "choose at least one", an IBAN that is required only when none is on file): the validation filter
/// lets it run with the binding's errors instead of showing the form at once, so the handler adds its own errors and every error of the request is shown together (04 7.3.5, 2.3.2;
/// T612, P5-7; DEMO_E2E_F6_5 steps 41-42). The handler must show the form again itself while the model state is invalid, before it writes anything.
/// </summary>
[AttributeUsage(AttributeTargets.Method, Inherited = false)]
public sealed class HandlerFieldRulesAttribute : Attribute
{
}
