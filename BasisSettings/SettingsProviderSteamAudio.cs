using System;
using System.Collections.Generic;
using SteamAudio;
using UnityEngine;
using UnityEngine.Scripting;
using UnityEngine.UI;

[assembly: AlwaysLinkAssembly]

namespace Basis.BasisUI
{
    public static class SettingsProviderSteamAudio
    {
        [RuntimeInitializeOnLoadMethod]
        private static void Register()
        {
            SettingsProvider.AddPackageSection(SettingsPackageSlot.AudioAdvanced, 0, BuildSections, ResetDefaults);
        }

        private static void BuildSections(RectTransform container, RectTransform page)
        {
            void RebuildLayout() => LayoutRebuilder.ForceRebuildLayoutImmediate(page);

            // ─────────────── STEAM AUDIO - HRTF ───────────────
            PanelDropdown dropdownInterpolation = null;
            PanelDropdown dropdownHrtfProfile = null;
            PanelSectionToggleHelpers.CreateCollapsibleBoxedSection(container,
                BasisLocalization.Get("settings.remoteAudio.hrtf"), () =>
            {
                PanelToggle toggleDirectBinaural = PanelToggle.CreateNewEntry(container);
                toggleDirectBinaural.Descriptor.SetTitle(BasisLocalization.Get("settings.remoteAudio.directBinaural"));
                toggleDirectBinaural.Descriptor.SetTooltip(BasisLocalization.Get("settings.remoteAudio.directBinaural.tooltip"));
                toggleDirectBinaural.AssignBinding(BasisSettingsDefaults.RADirectBinaural);

                /*
                PanelToggle togglePerspectiveCorrection = PanelToggle.CreateNewEntry(container);
                togglePerspectiveCorrection.Descriptor.SetTitle(BasisLocalization.Get("settings.remoteAudio.perspectiveCorrection"));
                togglePerspectiveCorrection.AssignBinding(BasisSettingsDefaults.RAPerspectiveCorrection);
                */
                dropdownInterpolation = PanelDropdown.CreateNewEntry(container);
                dropdownInterpolation.Descriptor.SetTitle(BasisLocalization.Get("settings.remoteAudio.hrtfInterpolation"));
                dropdownInterpolation.Descriptor.SetTooltip(BasisLocalization.Get("settings.remoteAudio.hrtfInterpolation.tooltip"));
                dropdownInterpolation.AssignLocalizedEntries(
                    new List<string> { "Nearest", "Bilinear" },
                    new List<string> { "settings.remoteAudio.interp.nearest", "settings.remoteAudio.interp.bilinear" });
                dropdownInterpolation.AssignBinding(BasisSettingsDefaults.RAInterpolation);

                dropdownHrtfProfile = PanelDropdown.CreateNewEntry(container);
                dropdownHrtfProfile.Descriptor.SetTitle(BasisLocalization.Get("settings.remoteAudio.hrtfProfile"));
                dropdownHrtfProfile.Descriptor.SetTooltip(BasisLocalization.Get("settings.remoteAudio.hrtfProfile.tooltip"));
                List<string> hrtfProfiles = GetHrtfProfileEntries();
                List<string> hrtfLabels = new List<string>(hrtfProfiles.Count);
                foreach (string profile in hrtfProfiles)
                    hrtfLabels.Add(profile == "Default" ? BasisLocalization.Get("settings.remoteAudio.hrtfProfile.default") : profile);
                dropdownHrtfProfile.AssignEntries(hrtfProfiles, hrtfLabels);
                dropdownHrtfProfile.AssignBinding(BasisSettingsDefaults.RAHrtfProfile);

                // HRTF sub-settings only visible when Direct Binaural is enabled
                bool binauralOn = BasisSettingsDefaults.RADirectBinaural.RawValue;
                //togglePerspectiveCorrection.Descriptor.SetActive(binauralOn);
                dropdownInterpolation.Descriptor.SetActive(binauralOn);
                dropdownHrtfProfile.Descriptor.SetActive(binauralOn);
                toggleDirectBinaural.OnValueChanged += (val) =>
                {
                    //togglePerspectiveCorrection.Descriptor.SetActive(val);
                    dropdownInterpolation.Descriptor.SetActive(val);
                    dropdownHrtfProfile.Descriptor.SetActive(val);
                    RebuildLayout();
                };
            }, false, visible =>
            {
                if (visible && dropdownInterpolation != null)
                {
                    bool binauralOn = BasisSettingsDefaults.RADirectBinaural.RawValue;
                    dropdownInterpolation.Descriptor.SetActive(binauralOn);
                    dropdownHrtfProfile.Descriptor.SetActive(binauralOn);
                }
                RebuildLayout();
            });

            // ─────────────── STEAM AUDIO - PROPAGATION ───────────────
            PanelDropdown dropdownDistanceAttenuationInput = null;
            PanelDropdown dropdownAirAbsorptionInput = null;
            PanelSlider sliderAirAbsorptionLow = null;
            PanelSlider sliderAirAbsorptionMid = null;
            PanelSlider sliderAirAbsorptionHigh = null;
            PanelSectionToggleHelpers.CreateCollapsibleBoxedSection(container,
                BasisLocalization.Get("settings.remoteAudio.propagation"), () =>
            {
                PanelToggle toggleDistanceAttenuation = PanelToggle.CreateNewEntry(container);
                toggleDistanceAttenuation.Descriptor.SetTitle(BasisLocalization.Get("settings.remoteAudio.distanceAttenuation"));
                toggleDistanceAttenuation.Descriptor.SetTooltip(BasisLocalization.Get("settings.remoteAudio.distanceAttenuation.tooltip"));
                toggleDistanceAttenuation.AssignBinding(BasisSettingsDefaults.RADistanceAttenuation);

                dropdownDistanceAttenuationInput = PanelDropdown.CreateNewEntry(container);
                dropdownDistanceAttenuationInput.Descriptor.SetTitle(BasisLocalization.Get("settings.remoteAudio.attenuationMode"));
                dropdownDistanceAttenuationInput.Descriptor.SetTooltip(BasisLocalization.Get("settings.remoteAudio.attenuationMode.tooltip"));
                dropdownDistanceAttenuationInput.AssignLocalizedEntries(
                    new List<string> { "Curve Driven", "Physics Based" },
                    new List<string> { "settings.remoteAudio.attenuation.curveDriven", "settings.remoteAudio.attenuation.physicsBased" });
                dropdownDistanceAttenuationInput.AssignBinding(BasisSettingsDefaults.RADistanceAttenuationInput);

                // Attenuation mode only visible when distance attenuation is enabled
                bool distAttenOn = BasisSettingsDefaults.RADistanceAttenuation.RawValue;
                dropdownDistanceAttenuationInput.Descriptor.SetActive(distAttenOn);
                toggleDistanceAttenuation.OnValueChanged += (val) =>
                {
                    dropdownDistanceAttenuationInput.Descriptor.SetActive(val);
                    RebuildLayout();
                };

                PanelToggle toggleAirAbsorption = PanelToggle.CreateNewEntry(container);
                toggleAirAbsorption.Descriptor.SetTitle(BasisLocalization.Get("settings.remoteAudio.airAbsorption"));
                toggleAirAbsorption.Descriptor.SetTooltip(BasisLocalization.Get("settings.remoteAudio.airAbsorption.tooltip"));
                toggleAirAbsorption.AssignBinding(BasisSettingsDefaults.RAAirAbsorption);

                dropdownAirAbsorptionInput = PanelDropdown.CreateNewEntry(container);
                dropdownAirAbsorptionInput.Descriptor.SetTitle(BasisLocalization.Get("settings.remoteAudio.airAbsorptionMode"));
                dropdownAirAbsorptionInput.Descriptor.SetTooltip(BasisLocalization.Get("settings.remoteAudio.airAbsorptionMode.tooltip"));
                dropdownAirAbsorptionInput.AssignLocalizedEntries(
                    new List<string> { "Simulation Defined", "User Defined" },
                    new List<string> { "settings.remoteAudio.airMode.simulation", "settings.remoteAudio.airMode.userDefined" });
                dropdownAirAbsorptionInput.AssignBinding(BasisSettingsDefaults.RAAirAbsorptionInput);

                sliderAirAbsorptionLow = PanelSlider.CreateEntryAndBind(
                    container,
                    PanelSlider.SliderSettings.Advanced(BasisLocalization.Get("settings.remoteAudio.airLow"), 0f, 1f, false, 2, ValueDisplayMode.Raw),
                    BasisSettingsDefaults.RAAirAbsorptionLow);
                sliderAirAbsorptionLow.Descriptor.SetTooltip(BasisLocalization.Get("settings.remoteAudio.airLow.tooltip"));

                sliderAirAbsorptionMid = PanelSlider.CreateEntryAndBind(
                    container,
                    PanelSlider.SliderSettings.Advanced(BasisLocalization.Get("settings.remoteAudio.airMid"), 0f, 1f, false, 2, ValueDisplayMode.Raw),
                    BasisSettingsDefaults.RAAirAbsorptionMid);
                sliderAirAbsorptionMid.Descriptor.SetTooltip(BasisLocalization.Get("settings.remoteAudio.airMid.tooltip"));

                sliderAirAbsorptionHigh = PanelSlider.CreateEntryAndBind(
                    container,
                    PanelSlider.SliderSettings.Advanced(BasisLocalization.Get("settings.remoteAudio.airHigh"), 0f, 1f, false, 2, ValueDisplayMode.Raw),
                    BasisSettingsDefaults.RAAirAbsorptionHigh);
                sliderAirAbsorptionHigh.Descriptor.SetTooltip(BasisLocalization.Get("settings.remoteAudio.airHigh.tooltip"));

                // Air absorption sub-settings visibility depends on air absorption toggle + mode
                bool airOn = BasisSettingsDefaults.RAAirAbsorption.RawValue;
                bool airUserDefined = string.Equals(BasisSettingsDefaults.RAAirAbsorptionInput.RawValue, "user defined", StringComparison.OrdinalIgnoreCase);
                dropdownAirAbsorptionInput.Descriptor.SetActive(airOn);
                sliderAirAbsorptionLow.Descriptor.SetActive(airOn && airUserDefined);
                sliderAirAbsorptionMid.Descriptor.SetActive(airOn && airUserDefined);
                sliderAirAbsorptionHigh.Descriptor.SetActive(airOn && airUserDefined);

                toggleAirAbsorption.OnValueChanged += (val) =>
                {
                    dropdownAirAbsorptionInput.Descriptor.SetActive(val);
                    bool userDefined = string.Equals(BasisSettingsDefaults.RAAirAbsorptionInput.RawValue, "user defined", StringComparison.OrdinalIgnoreCase);
                    sliderAirAbsorptionLow.Descriptor.SetActive(val && userDefined);
                    sliderAirAbsorptionMid.Descriptor.SetActive(val && userDefined);
                    sliderAirAbsorptionHigh.Descriptor.SetActive(val && userDefined);
                    RebuildLayout();
                };

                dropdownAirAbsorptionInput.OnValueChanged += (val) =>
                {
                    bool userDefined = string.Equals(val, "user defined", StringComparison.OrdinalIgnoreCase);
                    bool enabled = BasisSettingsDefaults.RAAirAbsorption.RawValue;
                    sliderAirAbsorptionLow.Descriptor.SetActive(enabled && userDefined);
                    sliderAirAbsorptionMid.Descriptor.SetActive(enabled && userDefined);
                    sliderAirAbsorptionHigh.Descriptor.SetActive(enabled && userDefined);
                    RebuildLayout();
                };
            }, false, visible =>
            {
                if (visible && dropdownDistanceAttenuationInput != null)
                {
                    dropdownDistanceAttenuationInput.Descriptor.SetActive(BasisSettingsDefaults.RADistanceAttenuation.RawValue);
                    bool airOn = BasisSettingsDefaults.RAAirAbsorption.RawValue;
                    bool airUserDefined = string.Equals(BasisSettingsDefaults.RAAirAbsorptionInput.RawValue, "user defined", StringComparison.OrdinalIgnoreCase);
                    dropdownAirAbsorptionInput.Descriptor.SetActive(airOn);
                    sliderAirAbsorptionLow.Descriptor.SetActive(airOn && airUserDefined);
                    sliderAirAbsorptionMid.Descriptor.SetActive(airOn && airUserDefined);
                    sliderAirAbsorptionHigh.Descriptor.SetActive(airOn && airUserDefined);
                }
                RebuildLayout();
            });

            // ─────────────── STEAM AUDIO - DIRECTIVITY ───────────────
            PanelSlider sliderDipoleWeight = null;
            PanelSlider sliderDipolePower = null;
            PanelSectionToggleHelpers.CreateCollapsibleBoxedSection(container,
                BasisLocalization.Get("settings.remoteAudio.directivity"), () =>
            {
                PanelToggle toggleDirectivity = PanelToggle.CreateNewEntry(container);
                toggleDirectivity.Descriptor.SetTitle(BasisLocalization.Get("settings.remoteAudio.directivity"));
                toggleDirectivity.Descriptor.SetTooltip(BasisLocalization.Get("settings.remoteAudio.directivity.toggle.tooltip"));
                toggleDirectivity.AssignBinding(BasisSettingsDefaults.RADirectivity);

                sliderDipoleWeight = PanelSlider.CreateEntryAndBind(
                    container,
                    PanelSlider.SliderSettings.Advanced(BasisLocalization.Get("settings.remoteAudio.dipoleWeight"), 0f, 1f, false, 2, ValueDisplayMode.Raw),
                    BasisSettingsDefaults.RADipoleWeight);
                sliderDipoleWeight.Descriptor.SetTooltip(BasisLocalization.Get("settings.remoteAudio.dipoleWeight.tooltip"));

                sliderDipolePower = PanelSlider.CreateEntryAndBind(
                    container,
                    PanelSlider.SliderSettings.Advanced(BasisLocalization.Get("settings.remoteAudio.dipolePower"), 0f, 4f, false, 2, ValueDisplayMode.Raw),
                    BasisSettingsDefaults.RADipolePower);
                sliderDipolePower.Descriptor.SetTooltip(BasisLocalization.Get("settings.remoteAudio.dipolePower.tooltip"));

                // Dipole sliders only visible when directivity is enabled
                bool directivityOn = BasisSettingsDefaults.RADirectivity.RawValue;
                sliderDipoleWeight.Descriptor.SetActive(directivityOn);
                sliderDipolePower.Descriptor.SetActive(directivityOn);
                toggleDirectivity.OnValueChanged += (val) =>
                {
                    sliderDipoleWeight.Descriptor.SetActive(val);
                    sliderDipolePower.Descriptor.SetActive(val);
                    RebuildLayout();
                };
            }, false, visible =>
            {
                if (visible && sliderDipoleWeight != null)
                {
                    bool directivityOn = BasisSettingsDefaults.RADirectivity.RawValue;
                    sliderDipoleWeight.Descriptor.SetActive(directivityOn);
                    sliderDipolePower.Descriptor.SetActive(directivityOn);
                }
                RebuildLayout();
            });

            // ─────────────── STEAM AUDIO - OCCLUSION ───────────────
            PanelDropdown dropdownOcclusionType = null;
            PanelSlider sliderOcclusionRadius = null;
            PanelSlider sliderOcclusionSamples = null;
            PanelSectionToggleHelpers.CreateCollapsibleBoxedSection(container,
                BasisLocalization.Get("settings.remoteAudio.occlusion"), () =>
            {
                PanelToggle toggleOcclusion = PanelToggle.CreateNewEntry(container);
                toggleOcclusion.Descriptor.SetTitle(BasisLocalization.Get("settings.remoteAudio.occlusion"));
                toggleOcclusion.Descriptor.SetTooltip(BasisLocalization.Get("settings.remoteAudio.occlusion.toggle.tooltip"));
                toggleOcclusion.AssignBinding(BasisSettingsDefaults.RAOcclusion);

                dropdownOcclusionType = PanelDropdown.CreateNewEntry(container);
                dropdownOcclusionType.Descriptor.SetTitle(BasisLocalization.Get("settings.remoteAudio.occlusionType"));
                dropdownOcclusionType.Descriptor.SetTooltip(BasisLocalization.Get("settings.remoteAudio.occlusionType.tooltip"));
                dropdownOcclusionType.AssignLocalizedEntries(
                    new List<string> { "Raycast", "Volumetric" },
                    new List<string> { "settings.remoteAudio.occlusionType.raycast", "settings.remoteAudio.occlusionType.volumetric" });
                dropdownOcclusionType.AssignBinding(BasisSettingsDefaults.RAOcclusionType);

                sliderOcclusionRadius = PanelSlider.CreateEntryAndBind(
                    container,
                    PanelSlider.SliderSettings.Advanced(BasisLocalization.Get("settings.remoteAudio.occlusionRadius"), 0f, 4f, false, 2, ValueDisplayMode.Meters),
                    BasisSettingsDefaults.RAOcclusionRadius);
                sliderOcclusionRadius.Descriptor.SetTooltip(BasisLocalization.Get("settings.remoteAudio.occlusionRadius.tooltip"));

                sliderOcclusionSamples = PanelSlider.CreateEntryAndBind(
                    container,
                    PanelSlider.SliderSettings.Advanced(BasisLocalization.Get("settings.remoteAudio.occlusionSamples"), 1f, 128f, true, 0, ValueDisplayMode.Raw),
                    BasisSettingsDefaults.RAOcclusionSamples);
                sliderOcclusionSamples.Descriptor.SetTooltip(BasisLocalization.Get("settings.remoteAudio.occlusionSamples.tooltip"));

                // Occlusion sub-settings only visible when occlusion is enabled
                bool occlusionOn = BasisSettingsDefaults.RAOcclusion.RawValue;
                dropdownOcclusionType.Descriptor.SetActive(occlusionOn);
                sliderOcclusionRadius.Descriptor.SetActive(occlusionOn);
                sliderOcclusionSamples.Descriptor.SetActive(occlusionOn);
                toggleOcclusion.OnValueChanged += (val) =>
                {
                    dropdownOcclusionType.Descriptor.SetActive(val);
                    sliderOcclusionRadius.Descriptor.SetActive(val);
                    sliderOcclusionSamples.Descriptor.SetActive(val);
                    RebuildLayout();
                };
            }, false, visible =>
            {
                if (visible && dropdownOcclusionType != null)
                {
                    bool occlusionOn = BasisSettingsDefaults.RAOcclusion.RawValue;
                    dropdownOcclusionType.Descriptor.SetActive(occlusionOn);
                    sliderOcclusionRadius.Descriptor.SetActive(occlusionOn);
                    sliderOcclusionSamples.Descriptor.SetActive(occlusionOn);
                }
                RebuildLayout();
            });

            // ─────────────── STEAM AUDIO - TRANSMISSION ───────────────
            PanelDropdown dropdownTransmissionType = null;
            PanelSlider sliderMaxTransmissionSurfaces = null;
            PanelSectionToggleHelpers.CreateCollapsibleBoxedSection(container,
                BasisLocalization.Get("settings.remoteAudio.transmission"), () =>
            {
                PanelToggle toggleTransmission = PanelToggle.CreateNewEntry(container);
                toggleTransmission.Descriptor.SetTitle(BasisLocalization.Get("settings.remoteAudio.transmission"));
                toggleTransmission.Descriptor.SetTooltip(BasisLocalization.Get("settings.remoteAudio.transmission.toggle.tooltip"));
                toggleTransmission.AssignBinding(BasisSettingsDefaults.RATransmission);

                dropdownTransmissionType = PanelDropdown.CreateNewEntry(container);
                dropdownTransmissionType.Descriptor.SetTitle(BasisLocalization.Get("settings.remoteAudio.transmissionType"));
                dropdownTransmissionType.Descriptor.SetTooltip(BasisLocalization.Get("settings.remoteAudio.transmissionType.tooltip"));
                dropdownTransmissionType.AssignLocalizedEntries(
                    new List<string> { "Frequency Independent", "Frequency Dependent" },
                    new List<string> { "settings.remoteAudio.transmissionType.independent", "settings.remoteAudio.transmissionType.dependent" });
                dropdownTransmissionType.AssignBinding(BasisSettingsDefaults.RATransmissionType);

                sliderMaxTransmissionSurfaces = PanelSlider.CreateEntryAndBind(
                    container,
                    PanelSlider.SliderSettings.Advanced(BasisLocalization.Get("settings.remoteAudio.transmissionSurfaces"), 1f, 8f, true, 0, ValueDisplayMode.Raw),
                    BasisSettingsDefaults.RAMaxTransmissionSurfaces);
                sliderMaxTransmissionSurfaces.Descriptor.SetTooltip(BasisLocalization.Get("settings.remoteAudio.transmissionSurfaces.tooltip"));

                // Transmission sub-settings only visible when transmission is enabled
                bool transmissionOn = BasisSettingsDefaults.RATransmission.RawValue;
                dropdownTransmissionType.Descriptor.SetActive(transmissionOn);
                sliderMaxTransmissionSurfaces.Descriptor.SetActive(transmissionOn);
                toggleTransmission.OnValueChanged += (val) =>
                {
                    dropdownTransmissionType.Descriptor.SetActive(val);
                    sliderMaxTransmissionSurfaces.Descriptor.SetActive(val);
                    RebuildLayout();
                };
            }, false, visible =>
            {
                if (visible && dropdownTransmissionType != null)
                {
                    bool transmissionOn = BasisSettingsDefaults.RATransmission.RawValue;
                    dropdownTransmissionType.Descriptor.SetActive(transmissionOn);
                    sliderMaxTransmissionSurfaces.Descriptor.SetActive(transmissionOn);
                }
                RebuildLayout();
            });
            /*
            // ─────────────── STEAM AUDIO - MIX GROUP ───────────────
            PanelElementDescriptor mixGroup =
                PanelElementDescriptor.CreateNew(PanelElementDescriptor.ElementStyles.Group, container);
            mixGroup.SetTitle(BasisLocalization.Get("settings.remoteAudio.mix"));
            mixGroup.SetDescription(BasisLocalization.Get("settings.remoteAudio.mix.description"));

            PanelSlider sliderDirectMixLevel = PanelSlider.CreateEntryAndBind(
                mixGroup,
                PanelSlider.SliderSettings.Advanced("Direct Mix Level", 0f, 1f, false, 2, ValueDisplayMode.Raw),
                BasisSettingsDefaults.RADirectMixLevel);

            // ─────────────── STEAM AUDIO - REFLECTIONS GROUP ───────────────
            PanelElementDescriptor reflectionsGroup =
                PanelElementDescriptor.CreateNew(PanelElementDescriptor.ElementStyles.Group, container);
            reflectionsGroup.SetTitle(BasisLocalization.Get("settings.remoteAudio.reflections"));
            reflectionsGroup.SetDescription(BasisLocalization.Get("settings.remoteAudio.reflections.description"));

            PanelToggle toggleReflections = PanelToggle.CreateNewEntry(reflectionsGroup);
            toggleReflections.Descriptor.SetTitle(BasisLocalization.Get("settings.remoteAudio.reflections"));
            toggleReflections.AssignBinding(BasisSettingsDefaults.RAReflections);

            PanelSlider sliderReflectionsMixLevel = PanelSlider.CreateEntryAndBind(
                reflectionsGroup,
                PanelSlider.SliderSettings.Advanced("Reflections Mix Level", 0f, 10f, false, 2, ValueDisplayMode.Raw),
                BasisSettingsDefaults.RAReflectionsMixLevel);

            PanelToggle toggleApplyHRTFToReflections = PanelToggle.CreateNewEntry(reflectionsGroup);
            toggleApplyHRTFToReflections.Descriptor.SetTitle(BasisLocalization.Get("settings.remoteAudio.applyHrtfReflections"));
            toggleApplyHRTFToReflections.AssignBinding(BasisSettingsDefaults.RAApplyHRTFToReflections);

            // Reflections sub-settings only visible when reflections is enabled
            bool reflectionsOn = BasisSettingsDefaults.RAReflections.RawValue;
            sliderReflectionsMixLevel.Descriptor.SetActive(reflectionsOn);
            toggleApplyHRTFToReflections.Descriptor.SetActive(reflectionsOn);
            toggleReflections.OnValueChanged += (val) =>
            {
                sliderReflectionsMixLevel.Descriptor.SetActive(val);
                toggleApplyHRTFToReflections.Descriptor.SetActive(val);
                reflectionsGroup.ForceRebuild();
            };
            */

            PanelSlider sliderWorldReflectionPlayers = PanelSlider.CreateEntryAndBind(
                container,
                PanelSlider.SliderSettings.Advanced(BasisLocalization.Get("settings.remoteAudio.worldReflectionPlayers"), 0f, 64f, true, 0, ValueDisplayMode.Raw),
                BasisSettingsDefaults.RAWorldReflectionPlayers);
            sliderWorldReflectionPlayers.Descriptor.SetTooltip(BasisLocalization.Get("settings.remoteAudio.worldReflectionPlayers.tooltip"));
        }

        private static List<string> GetHrtfProfileEntries()
        {
#if STEAMAUDIO_ENABLED
            string[] names = (SteamAudioManager.Singleton != null) ? SteamAudioManager.Singleton.hrtfNames : null;
            if (names != null && names.Length > 0)
            {
                List<string> list = new List<string>(names.Length);
                for (int i = 0; i < names.Length; i++)
                {
                    if (!string.IsNullOrEmpty(names[i]))
                    {
                        list.Add(names[i]);
                    }
                }
                if (list.Count > 0)
                {
                    return list;
                }
            }
#endif
            return new List<string> { "Default" };
        }

        private static void ResetDefaults()
        {
            // HRTF
            BasisSettingsDefaults.RADirectBinaural.ResetToDefault();
            BasisSettingsDefaults.RAPerspectiveCorrection.ResetToDefault();
            BasisSettingsDefaults.RAInterpolation.ResetToDefault();
            BasisSettingsDefaults.RAHrtfProfile.ResetToDefault();

            // Propagation
            BasisSettingsDefaults.RADistanceAttenuation.ResetToDefault();
            BasisSettingsDefaults.RADistanceAttenuationInput.ResetToDefault();
            BasisSettingsDefaults.RAAirAbsorption.ResetToDefault();
            BasisSettingsDefaults.RAAirAbsorptionInput.ResetToDefault();
            BasisSettingsDefaults.RAAirAbsorptionLow.ResetToDefault();
            BasisSettingsDefaults.RAAirAbsorptionMid.ResetToDefault();
            BasisSettingsDefaults.RAAirAbsorptionHigh.ResetToDefault();

            // Directivity
            BasisSettingsDefaults.RADirectivity.ResetToDefault();
            BasisSettingsDefaults.RADipoleWeight.ResetToDefault();
            BasisSettingsDefaults.RADipolePower.ResetToDefault();

            // Occlusion
            BasisSettingsDefaults.RAOcclusion.ResetToDefault();
            BasisSettingsDefaults.RAOcclusionType.ResetToDefault();
            BasisSettingsDefaults.RAOcclusionRadius.ResetToDefault();
            BasisSettingsDefaults.RAOcclusionSamples.ResetToDefault();

            // Transmission
            BasisSettingsDefaults.RATransmission.ResetToDefault();
            BasisSettingsDefaults.RATransmissionType.ResetToDefault();
            BasisSettingsDefaults.RAMaxTransmissionSurfaces.ResetToDefault();

            // Mix
            BasisSettingsDefaults.RADirectMixLevel.ResetToDefault();

            // Reflections
            BasisSettingsDefaults.RAReflections.ResetToDefault();
            BasisSettingsDefaults.RAReflectionsMixLevel.ResetToDefault();
            BasisSettingsDefaults.RAApplyHRTFToReflections.ResetToDefault();
            BasisSettingsDefaults.RAWorldReflectionPlayers.ResetToDefault();

            SettingsProviderRemoteAudio.ApplyRemoteAudioToAll();
        }
    }
}
