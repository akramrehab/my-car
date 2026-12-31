#pragma once

#include "CoreMinimal.h"
#include "DZMusicInfo.generated.h"

USTRUCT(BlueprintType)
struct FDZMusicInfo
{
    GENERATED_BODY()

    UPROPERTY(EditAnywhere, BlueprintReadWrite)
    FString TrackName;

    UPROPERTY(EditAnywhere, BlueprintReadWrite)
    FString LocalFilePath;

    UPROPERTY(EditAnywhere, BlueprintReadWrite)
    bool bIsPlaying = false;
};
