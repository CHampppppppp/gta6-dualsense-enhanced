# Credits and sources

[CHampppppppp](https://github.com/CHampppppppp) maintains the integration, installation wizard and release checks. This independent patch builds on the following work.

| Source | Contribution | Revision |
| --- | --- | --- |
| [VODKA 0.9.2](https://git.gtahub.st/skuza/vodka/src/tag/v0.9.2), skuza and contributors | Windows host, launcher, native DualSense support and controller settings, based on LARP | `330ec3044bb28214297d22537148ecd81efd78fd` |
| [kGierek, #2443](https://git.gtahub.st/github/skuza-oss--vodka/pulls/2443) | Weapon profiles, trigger effects and in-game settings | `ae757c7253d6bba6ba0429bd867eb4ad07d6e59f` |
| [mitschud, #3695](https://git.gtahub.st/github/skuza-oss--vodka/pulls/3695) | Footstep timing and surfaces, rain, gear changes and impact feedback | `56af8ec3e88dc41f8a917c1c3501a7cfdb9a9b2f` |

The 0.9.2 patch feeds additional events into VODKA’s existing output paths. The speaker follows the last physical controller through keyboard and mouse input. It receives the direct police scanner feed while positional radio stays in the world. VODKA handles the USB and Bluetooth transports, trigger strength, button mapping and light settings. The local F10 controls stay separate from launcher profiles. Rain feedback also credits FloridaWeatherFix.

## Earlier versions

The [0.9.0 integration](https://github.com/CHampppppppp/gta6-dualsense-enhanced/tree/v0.9.0.1) also used work by [a-elkaim and mihaits, #3451](https://git.gtahub.st/github/skuza-oss--vodka/pulls/3451) and [AtomicMarshmallow, #544](https://git.gtahub.st/github/skuza-oss--vodka/pulls/544). The PS5 effects build on [Chris346logo’s DualSense PS5 Parity](https://github.com/Chris346logo/dualsense-ps5-parity). Thanks to yadavsachinX for the upstream trigger-release work (#4703).

Distributed under [GPL-3.0-or-later](LICENSE). This project is independent of Sony, Rockstar Games and the VODKA maintainers.
