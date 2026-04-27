Imports Windows.Services.Store

Module LicenseManager
    Public Enum LicenseTier
        FreeTier
        MilitaryTier
        PaidTier
    End Enum

    Public Enum SubscriptionStatus
        NotPurchased
        Active
        Trial
        GracePeriod
        Expired
    End Enum

    ' Store product IDs
    Private Const StandardProductId As String = "unlimitedAnnual"
    Private Const MilitaryProductId As String = "unlimitedAnnualMilitary"

    Private ctx As StoreContext

    ' Public state
    Public Property CurrentTier As LicenseTier = LicenseTier.FreeTier
    Public Property SubscriptionState As SubscriptionStatus = SubscriptionStatus.NotPurchased
    Public Property IsMilitaryPerk As Boolean = False

    ' Event raised whenever the license changes
    Public Event LicenseChanged()

    ' Initialize StoreContext and check license
    Public Async Function InitializeAsync() As Task
        ctx = StoreContext.GetDefault()
        Await RefreshLicenseAsync()
    End Function

    ' Re-check subscription status
    Public Async Function RefreshLicenseAsync() As Task
        Dim license = Await ctx.GetAppLicenseAsync()
        Dim paid As Boolean = False
        Dim subStatus As SubscriptionStatus = SubscriptionStatus.NotPurchased

        ' Check standard subscription
        If license.AddOnLicenses.ContainsKey(StandardProductId) Then
            Dim sub1 = license.AddOnLicenses(StandardProductId)

            If sub1.IsActive Then
                paid = True
                subStatus = If(sub1.IsInTrialPeriod, SubscriptionStatus.Trial, SubscriptionStatus.Active)
            Else
                subStatus = SubscriptionStatus.Expired
            End If
        End If

        ' Check military subscription
        If license.AddOnLicenses.ContainsKey(MilitaryProductId) Then
            Dim sub2 = license.AddOnLicenses(MilitaryProductId)

            If sub2.IsActive Then
                paid = True
                subStatus = If(sub2.IsInTrialPeriod, SubscriptionStatus.Trial, SubscriptionStatus.Active)
            Else
                subStatus = SubscriptionStatus.Expired
            End If
        End If

        SubscriptionState = subStatus

        ' Determine tier
        If paid Then
            CurrentTier = LicenseTier.PaidTier
        ElseIf IsMilitaryPerk Then
            CurrentTier = LicenseTier.MilitaryTier
        Else
            CurrentTier = LicenseTier.FreeTier
        End If

        RaiseEvent LicenseChanged()
    End Function

    ' Purchase subscription (auto-selects military or standard)
    Public Async Function PurchaseSubscriptionAsync() As Task
        Dim productId As String =
            If(IsMilitaryPerk, MilitaryProductId, StandardProductId)

        Dim result = Await ctx.RequestPurchaseAsync(productId)

        ' Always refresh after purchase attempt
        Await RefreshLicenseAsync()
    End Function

End Module
