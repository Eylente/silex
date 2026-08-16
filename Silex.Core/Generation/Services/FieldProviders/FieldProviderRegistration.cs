using Silex.Core.Generation.Services.FieldProviders.Address;
using Silex.Core.Generation.Services.FieldProviders.Commerce;
using Silex.Core.Generation.Services.FieldProviders.Company;
using Silex.Core.Generation.Services.FieldProviders.Custom;
using Silex.Core.Generation.Services.FieldProviders.Dates;
using Silex.Core.Generation.Services.FieldProviders.Finance;
using Silex.Core.Generation.Services.FieldProviders.Internet;
using Silex.Core.Generation.Services.FieldProviders.Lorem;
using Silex.Core.Generation.Services.FieldProviders.Person;
using Silex.Core.Generation.Services.FieldProviders.Phones;
using Silex.Core.Generation.Services.FieldProviders.System;
using Silex.Core.Generation.Services.FieldProviders.Vehicle;

namespace Silex.Core.Generation.Services.FieldProviders;

public static class FieldProviderRegistration
{
    public static void RegisterBuiltInProviders(this FieldTypeRegistry registry)
    {
        // Person
        registry.Register(new PersonGenderProvider());
        registry.Register(new PersonFirstNameProvider());
        registry.Register(new PersonLastNameProvider());
        registry.Register(new PersonLoginProvider());
        registry.Register(new PersonPasswordProvider());
        registry.Register(new PersonAgeProvider());
        registry.Register(new PersonJobTitleProvider());
        registry.Register(new PersonJobDescriptorProvider());
        registry.Register(new PersonJobAreaProvider());
        registry.Register(new PersonJobTypeProvider());

        // Internet
        registry.Register(new InternetEmailProvider());
        registry.Register(new InternetExampleEmailProvider());
        registry.Register(new InternetIpAddressProvider());
        registry.Register(new InternetAvatarProvider());
        registry.Register(new InternetDomainNameProvider());
        registry.Register(new InternetDomainWordProvider());
        registry.Register(new InternetDomainSuffixProvider());
        registry.Register(new InternetPortProvider());
        registry.Register(new InternetMacAddressProvider());
        registry.Register(new InternetUserAgentProvider());
        registry.Register(new InternetColorProvider());
        registry.Register(new InternetProtocolProvider());
        registry.Register(new InternetUrlProvider());
        registry.Register(new InternetUrlWithPathProvider());

        // Phone / Address
        registry.Register(new PhoneNumberProvider());
        registry.Register(new AddressCityProvider());
        registry.Register(new AddressStreetProvider());
        registry.Register(new AddressZipCodeProvider());
        registry.Register(new AddressCountryProvider());
        registry.Register(new AddressStateProvider());
        registry.Register(new AddressSecondaryProvider());
        registry.Register(new AddressLatitudeProvider());
        registry.Register(new AddressLongitudeProvider());
        registry.Register(new AddressCountyProvider());

        // Company
        registry.Register(new CompanyNameProvider());
        registry.Register(new CompanyCatchPhraseProvider());
        registry.Register(new CompanyBsPhraseProvider());
        registry.Register(new CompanySuffixProvider());
        
        // Commerce
        registry.Register(new CommerceProductNameProvider());
        registry.Register(new CommerceProductProvider());
        registry.Register(new CommercePriceProvider());
        registry.Register(new CommerceColorProvider());
        registry.Register(new CommerceProductAdjectiveProvider());
        registry.Register(new CommerceProductMaterialProvider());
        registry.Register(new CommerceDepartmentProvider());
        registry.Register(new CommerceCategoryProvider());
        registry.Register(new CommerceEan8Provider());
        registry.Register(new CommerceEan13Provider());

        // Finance
        registry.Register(new FinanceIbanProvider());
        registry.Register(new FinanceCreditCardNumberProvider());
        registry.Register(new FinanceCreditCardCvvProvider());
        registry.Register(new FinanceTransactionAmountProvider());
        registry.Register(new FinanceTransactionTypeProvider());
        registry.Register(new FinanceAccountNumberProvider());
        registry.Register(new FinanceAccountNameProvider());
        registry.Register(new FinanceCurrencyProvider());
        registry.Register(new FinanceBicProvider());
        registry.Register(new FinanceRoutingNumberProvider());
        registry.Register(new FinanceBitcoinAddressProvider());
        registry.Register(new FinanceEthereumAddressProvider());

        // Vehicle
        registry.Register(new VehicleVinProvider());
        registry.Register(new VehicleManufacturerProvider());
        registry.Register(new VehicleModelProvider());
        registry.Register(new VehicleTypeProvider());
        registry.Register(new VehicleFuelProvider());

        // DateTime
        registry.Register(new DateTimeBetweenProvider());
        registry.Register(new DateTimeRecentProvider());
        registry.Register(new DateTimeSoonProvider());
        registry.Register(new DateTimePastProvider());
        registry.Register(new DateTimeFutureProvider());
        registry.Register(new DateTimeTimespanProvider());
        registry.Register(new DateTimeMonthProvider());
        registry.Register(new DateTimeWeekdayProvider());

        // Lorem
        registry.Register(new LoremWordProvider());
        registry.Register(new LoremWordsProvider());
        registry.Register(new LoremLettersProvider());
        registry.Register(new LoremSentenceProvider());
        registry.Register(new LoremSentencesProvider());
        registry.Register(new LoremParagraphProvider());
        registry.Register(new LoremParagraphsProvider());
        registry.Register(new LoremLinesProvider());
        registry.Register(new LoremSlugProvider());
        registry.Register(new LoremTextProvider());

        // System
        registry.Register(new SystemUuidProvider());
        registry.Register(new SystemFilePathProvider());
        registry.Register(new SystemFileNameProvider());
        registry.Register(new SystemCommonFileNameProvider());
        registry.Register(new SystemDirectoryPathProvider());
        registry.Register(new SystemMimeTypeProvider());
        registry.Register(new SystemFileTypeProvider());
        registry.Register(new SystemFileExtProvider());
        registry.Register(new SystemSemverProvider());
        registry.Register(new SystemVersionProvider());

        // Custom
        registry.Register(new CustomListProvider());
        registry.Register(new CustomPatternProvider());
        registry.Register(new CustomRangeProvider());
    }
}