// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class DesignPatterns : ModuleRules
{
	public DesignPatterns(ReadOnlyTargetRules Target) : base(Target)
	{
		PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;

		PublicDependencyModuleNames.AddRange(new string[] {
			"Core",
			"CoreUObject",
			"Engine",
			"InputCore",
			"EnhancedInput",
			"AIModule",
			"StateTreeModule",
			"GameplayStateTreeModule",
			"UMG",
			"Slate"
		});

		PrivateDependencyModuleNames.AddRange(new string[] { });

		PublicIncludePaths.AddRange(new string[] {
			"DesignPatterns",
			"DesignPatterns/Variant_Platforming",
			"DesignPatterns/Variant_Platforming/Animation",
			"DesignPatterns/Variant_Combat",
			"DesignPatterns/Variant_Combat/AI",
			"DesignPatterns/Variant_Combat/Animation",
			"DesignPatterns/Variant_Combat/Gameplay",
			"DesignPatterns/Variant_Combat/Interfaces",
			"DesignPatterns/Variant_Combat/UI",
			"DesignPatterns/Variant_SideScrolling",
			"DesignPatterns/Variant_SideScrolling/AI",
			"DesignPatterns/Variant_SideScrolling/Gameplay",
			"DesignPatterns/Variant_SideScrolling/Interfaces",
			"DesignPatterns/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
