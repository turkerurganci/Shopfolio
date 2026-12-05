using Shopfolio.Modules.Membership.Contracts.Results;
using Shopfolio.Pages.Components;

namespace Shopfolio.UnitTests.Pages;

/// <summary>The revert link's landing states (T519; 04 5.28; 07 UC-75, UC-76): the button belongs to the revert step alone, a result code counts only on a used link, every other state is the invalid one.</summary>
public sealed class EmailRevertLandingsTests
{
    [Fact]
    public void AValidLink_IsTheRevertStep_WithTheOneButtonNamedForTheOperation_T519_KK1()
    {
        EmailRevertLanding landing = EmailRevertLandings.Of(VerificationLinkStatus.Valid, done: false, notApplied: false);

        Assert.Equal(EmailRevertLandings.RevertStep, landing.Sentence);
        Assert.Equal(EmailRevertLandings.ButtonLabel, landing.ButtonLabel);
    }

    [Fact]
    public void AResultCode_OnAValidLink_DoesNotTellTheRevertIsDone_T519_KK2()
    {
        EmailRevertLanding landing = EmailRevertLandings.Of(VerificationLinkStatus.Valid, done: true, notApplied: false);

        Assert.Equal(EmailRevertLandings.RevertStep, landing.Sentence);
    }

    [Fact]
    public void AUsedLink_WithTheResultCode_TellsTheResult_AndWithoutItTellsThatTheRevertWasDone_T519_KK2()
    {
        EmailRevertLanding withCode = EmailRevertLandings.Of(VerificationLinkStatus.Used, done: true, notApplied: false);
        EmailRevertLanding without = EmailRevertLandings.Of(VerificationLinkStatus.Used, done: false, notApplied: false);

        Assert.Equal(EmailRevertLandings.Reverted, withCode.Sentence);
        Assert.Equal(EmailRevertLandings.UsedEarlier, without.Sentence);
        Assert.Null(withCode.ButtonLabel);
        Assert.Null(without.ButtonLabel);
    }

    [Theory]
    [InlineData(VerificationLinkStatus.Missing)]
    [InlineData(VerificationLinkStatus.Expired)]
    [InlineData(VerificationLinkStatus.Superseded)]
    public void EveryOtherState_IsTheInvalidOne_WithoutAButton_AndACodeChangesNothing_T519_KK2(VerificationLinkStatus status)
    {
        EmailRevertLanding plain = EmailRevertLandings.Of(status, done: false, notApplied: false);
        EmailRevertLanding coded = EmailRevertLandings.Of(status, done: true, notApplied: false);

        Assert.Equal(EmailRevertLandings.Invalid, plain.Sentence);
        Assert.Equal(EmailRevertLandings.Invalid, coded.Sentence);
        Assert.Null(plain.ButtonLabel);
    }

    [Fact]
    public void TheNotAppliedState_NamesTheOtherAccountAndTheContactPage_WithoutAButton_T519_KK7()
    {
        EmailRevertLanding landing = EmailRevertLandings.Of(VerificationLinkStatus.Valid, done: false, notApplied: true);

        Assert.Equal(EmailRevertLandings.NotApplied, landing.Sentence);
        Assert.Contains("başka bir hesaba ait", landing.Sentence, StringComparison.Ordinal);
        Assert.Contains("İletişim", landing.Sentence, StringComparison.Ordinal);
        Assert.Null(landing.ButtonLabel);
    }

    /// <summary>
    /// T609 (P2-9; DEMO_E2E_F6_2 step 47): the step and the result read "hesabın şifresi varsa geçersiz oldu … şifresi varsa … gönderildi" - a hedge about the account the system knows. They say what
    /// happens as 04 5.28.3 writes it: the password is no longer valid and a reset link goes to the earlier address.
    /// </summary>
    [Theory]
    [InlineData(nameof(EmailRevertLandings.RevertStep))]
    [InlineData(nameof(EmailRevertLandings.Reverted))]
    public void TheRevertSentences_AreUnconditional_P2_9(string member)
    {
        string sentence = (string)typeof(EmailRevertLandings).GetField(member)!.GetValue(null)!;

        Assert.DoesNotContain("varsa", sentence, StringComparison.Ordinal);
        Assert.Contains("şifre sıfırlama bağlantısı", sentence, StringComparison.Ordinal);
    }

    /// <summary>
    /// T610 (P3-7; DEMO_E2E_F6_3 step 47): the result said "Değişiklik süresince bağlanan Google girişi kaldırıldı" for an account that never had a Google sign-in. The sentence is shown only when the
    /// revert removed one (04 5.28.3 "varsa": a conditional showing, not a conditional wording); both states are told.
    /// </summary>
    [Fact]
    public void TheResult_TellsTheGoogleRemoval_OnlyWhenOneWasRemoved_T610_P37()
    {
        EmailRevertLanding removed = EmailRevertLandings.Of(VerificationLinkStatus.Used, done: true, notApplied: false, googleRemoved: true);
        EmailRevertLanding none = EmailRevertLandings.Of(VerificationLinkStatus.Used, done: true, notApplied: false, googleRemoved: false);

        Assert.Contains("Google girişi kaldırıldı", removed.Sentence, StringComparison.Ordinal);
        Assert.DoesNotContain("Google", none.Sentence, StringComparison.Ordinal);
        Assert.Equal(EmailRevertLandings.Reverted, none.Sentence);
        Assert.Equal(EmailRevertLandings.RevertedWithGoogleRemoved, removed.Sentence);
        foreach (string sentence in new[] { removed.Sentence, none.Sentence })
        {
            Assert.DoesNotContain("varsa", sentence, StringComparison.Ordinal);
            Assert.Contains("şifre sıfırlama bağlantısı", sentence, StringComparison.Ordinal);
        }
    }
}
