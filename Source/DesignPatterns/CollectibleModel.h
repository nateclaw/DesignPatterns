// Fill out your copyright notice in the Description page of Project Settings.

#pragma once

#include "CoreMinimal.h"
#include "CollectibleModel.generated.h"

USTRUCT(BlueprintType)
struct FCollectibleModel
{
	GENERATED_BODY()

	// A type
	UPROPERTY(EditAnywhere, BlueprintReadWrite, Category = "Item")
	FName type = NAME_None;

	// A value
	UPROPERTY(EditAnywhere, BlueprintReadWrite, Category = "Item")
	int32 Value = 0;

	// An id
	UPROPERTY(EditAnywhere, BlueprintReadWrite, Category = "Item")
	int32 id = 0;
};
