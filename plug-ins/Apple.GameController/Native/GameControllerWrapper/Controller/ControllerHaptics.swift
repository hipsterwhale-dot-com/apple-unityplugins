//
//  ControllerHapticPatterns.swift
//  GameControllerWrapper
//
//  Copyright © 2020 Apple, Inc. All rights reserved.
//

import Foundation
import CoreHaptics
import GameController

@_cdecl("GameControllerWrapper_CreateHapticsEngine")
public func GameControllerWrapper_CreateHapticsEngine
(
    uniqueId: char_p,
    locality: GCWHapticsLocality
) -> UnsafeMutableRawPointer?
{
    let controller = _controllerMapping.elements[uniqueId.toString()];
    let withLocality = _getHapticsLocality(locality: locality);
    
    if #available(iOS 14.0, tvOS 14, macOS 11.0, *) {
        if(controller != nil && controller!.haptics != nil) {
            if let engine = controller!.haptics!.createEngine(withLocality: withLocality) {
                let pointer = Unmanaged.passRetained(engine).toOpaque();
                return pointer;
            }
        }
    }
    
    return UnsafeMutableRawPointer?.none;
}

@available(iOS 14.0, tvOS 14.0, macOS 11.0, *)
fileprivate func _getHapticsLocality(locality : GCWHapticsLocality) -> GCHapticsLocality {
    switch locality {
    case Default:
        return GCHapticsLocality.default;
    case All:
        return GCHapticsLocality.all;
    case Handles:
        return GCHapticsLocality.handles;
    case LeftHandle:
        return GCHapticsLocality.leftHandle;
    case RightHandle:
        return GCHapticsLocality.rightHandle;
    case Triggers:
        return GCHapticsLocality.triggers;
    case LeftTrigger:
        return GCHapticsLocality.leftTrigger;
    case RightTrigger:
        return GCHapticsLocality.rightTrigger;
    default:
        return GCHapticsLocality.default;
    }
}
