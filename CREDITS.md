# Credits and source provenance

This independent project combines work from several controller branches. The integration, installer and packaging here are maintained by [CHampppppppp](https://github.com/CHampppppppp). Original authors retain credit for their work.

| Source | Contribution | Revision used |
| --- | --- | --- |
| [VODKA](https://git.vodka.build/skuza/vodka/src/tag/v0.9.0), skuza and contributors | Windows host, launcher, settings and input APIs, based on LARP | `e71f45ab581e2a6e4562e3dd4413ee72a29add5b` |
| [a-elkaim, #3451](https://git.gtahub.st/github/skuza-oss--vodka/pulls/3451) | Native USB and Bluetooth output, controller audio, speaker and launcher controls, including contributions by mihaits | `d0a3dc15ed59e2b1aaf6829658bbae6ccf92b47b` |
| [AtomicMarshmallow, #544](https://git.gtahub.st/github/skuza-oss--vodka/pulls/544) | PS5 effect calculations, SDL transport and recorded test inputs | `b8b30f82c7488c73af9e8309c291ea829d5e00d5` |
| [kGierek, #2443](https://git.gtahub.st/github/skuza-oss--vodka/pulls/2443) | Enhanced adaptive triggers and in-game controls | `ae757c7253d6bba6ba0429bd867eb4ad07d6e59f` |
| [mitschud, #3695](https://git.gtahub.st/github/skuza-oss--vodka/pulls/3695) | Footsteps, rain, gear changes, impacts, motor tuning and F10 controls | `56af8ec3e88dc41f8a917c1c3501a7cfdb9a9b2f` |

The PS5 effects build on [Chris346logo's DualSense PS5 Parity](https://github.com/Chris346logo/dualsense-ps5-parity), revision `e70d8a8`. Rain feedback also credits FloridaWeatherFix. Thanks to yadavsachinX for the upstream trigger-release work (#4703). The integration uses the native transport's retry mechanism.

The combined patch connects the environmental effects to the native output, accounts for gain applied later in the audio path and tests partial buffers, footstep timing and trigger release. It includes upstream contributions, attribution comments and synthetic or recorded controller test fixtures. The fixtures came from the contributor branches.

Distributed under [GPL-3.0-or-later](LICENSE). The source patch is against the exact public base revision listed above. This project is independent of Sony, Rockstar Games and the VODKA maintainers.
