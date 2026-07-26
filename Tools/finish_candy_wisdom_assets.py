"""Generate store icons, adaptive layers, level previews, portrait crops, and Level 6-10 scenes."""
from __future__ import annotations

import shutil
import uuid
from pathlib import Path

from PIL import Image, ImageDraw

ROOT = Path(r"C:\git\DzenMatchThree")
MARKETING = ROOT / "Publish" / "Marketing_1920x1080"
ICON_DIR = ROOT / "Assets" / "Art" / "MainIcon"
MEDITATION = ROOT / "Assets" / "Art" / "Meditation"
SCENES = ROOT / "Assets" / "Scenes"
PREVIEWS = ROOT / "Assets" / "Resources" / "LevelPreviews"
PORTRAIT = MARKETING / "Portrait"


def new_guid() -> str:
    return uuid.uuid4().hex


def write_texture_meta(path: Path, guid: str, *, max_size: int = 1024, as_default: bool = True) -> None:
    texture_type = 0 if as_default else 8  # Default vs Sprite
    meta = f"""fileFormatVersion: 2
guid: {guid}
TextureImporter:
  internalIDToNameTable: []
  externalObjects: {{}}
  serializedVersion: 13
  mipmaps:
    mipMapMode: 0
    enableMipMap: 0
    sRGBTexture: 1
    linearTexture: 0
    fadeOut: 0
    borderMipMap: 0
    mipMapsPreserveCoverage: 0
    alphaTestReferenceValue: 0.5
    mipMapFadeDistanceStart: 1
    mipMapFadeDistanceEnd: 3
  bumpmap:
    convertToNormalMap: 0
    externalNormalMap: 0
    heightScale: 0.25
    normalMapFilter: 0
    flipGreenChannel: 0
  isReadable: 0
  streamingMipmaps: 0
  streamingMipmapsPriority: 0
  vTOnly: 0
  ignoreMipmapLimit: 0
  grayScaleToAlpha: 0
  generateCubemap: 6
  cubemapConvolution: 0
  seamlessCubemap: 0
  textureFormat: 1
  maxTextureSize: {max_size}
  textureSettings:
    serializedVersion: 2
    filterMode: 1
    aniso: 1
    mipBias: 0
    wrapU: 1
    wrapV: 1
    wrapW: 1
  nPOTScale: 0
  lightmap: 0
  compressionQuality: 50
  spriteMode: 0
  spriteExtrude: 1
  spriteMeshType: 1
  alignment: 0
  spritePivot: {{x: 0.5, y: 0.5}}
  spritePixelsToUnits: 100
  spriteBorder: {{x: 0, y: 0, z: 0, w: 0}}
  spriteGenerateFallbackPhysicsShape: 1
  alphaUsage: 1
  alphaIsTransparency: 1
  spriteTessellationDetail: -1
  textureType: {texture_type}
  textureShape: 1
  singleChannelComponent: 0
  flipbookRows: 1
  flipbookColumns: 1
  maxTextureSizeSet: 0
  compressionQualitySet: 0
  textureFormatSet: 0
  ignorePngGamma: 0
  applyGammaDecoding: 0
  swizzle: 50462976
  cookieLightType: 0
  platformSettings:
  - serializedVersion: 4
    buildTarget: DefaultTexturePlatform
    maxTextureSize: {max_size}
    resizeAlgorithm: 0
    textureFormat: -1
    textureCompression: 1
    compressionQuality: 50
    crunchedCompression: 0
    allowsAlphaSplitting: 0
    overridden: 0
    ignorePlatformSupport: 0
    androidETC2FallbackOverride: 0
    forceMaximumCompressionQuality_BC6H_BC7: 0
  - serializedVersion: 4
    buildTarget: Android
    maxTextureSize: {max_size}
    resizeAlgorithm: 0
    textureFormat: -1
    textureCompression: 1
    compressionQuality: 50
    crunchedCompression: 0
    allowsAlphaSplitting: 0
    overridden: 0
    ignorePlatformSupport: 0
    androidETC2FallbackOverride: 0
    forceMaximumCompressionQuality_BC6H_BC7: 0
  spriteSheet:
    serializedVersion: 2
    sprites: []
    outline: []
    physicsShape: []
    bones: []
    spriteID: 
    internalID: 0
    vertices: []
    indices: 
    edges: []
    weights: []
    secondaryTextures: []
    nameFileIdTable: {{}}
  mipmapLimitGroupName: 
  pSDRemoveMatte: 0
  userData: 
  assetBundleName: 
  assetBundleVariant: 
"""
    path.write_text(meta, encoding="utf-8")


def write_scene_meta(path: Path, guid: str) -> None:
    path.write_text(
        f"""fileFormatVersion: 2
guid: {guid}
DefaultImporter:
  externalObjects: {{}}
  userData: 
  assetBundleName: 
  assetBundleVariant: 
""",
        encoding="utf-8",
    )


def ensure_icons() -> dict[str, str]:
    concept = Image.open(MARKETING / "icon_concept.png").convert("RGBA")
    ICON_DIR.mkdir(parents=True, exist_ok=True)

    bak = ICON_DIR / "MainIcon_plain_lollipop_backup.png"
    if not bak.exists() and (ICON_DIR / "MainIcon.png").exists():
        shutil.copy2(ICON_DIR / "MainIcon.png", bak)

    concept.save(ICON_DIR / "MainIcon.png")
    concept.resize((512, 512), Image.Resampling.LANCZOS).save(ICON_DIR / "MainIconNoBg512.png")
    concept.resize((512, 512), Image.Resampling.LANCZOS).save(ICON_DIR / "MainIconNoBg.png")

    # Solid adaptive background matching night sky
    bg = Image.new("RGBA", (1024, 1024), (14, 20, 52, 255))
    draw = ImageDraw.Draw(bg)
    for i in range(1024):
        t = i / 1023
        color = (
            int(10 + 18 * t),
            int(14 + 12 * t),
            int(40 + 50 * t),
            255,
        )
        draw.line([(0, i), (1023, i)], fill=color)
    bg_path = ICON_DIR / "AdaptiveIconBackground.png"
    bg.save(bg_path)

    fg = Image.new("RGBA", (1024, 1024), (0, 0, 0, 0))
    safe = 720
    scaled = concept.resize((safe, safe), Image.Resampling.LANCZOS)
    ox = (1024 - safe) // 2
    oy = (1024 - safe) // 2
    fg.paste(scaled, (ox, oy), scaled)
    fg_path = ICON_DIR / "AdaptiveIconForeground.png"
    fg.save(fg_path)

    guids = {}
    # Keep existing MainIcon guid from meta if present
    main_meta = ICON_DIR / "MainIcon.png.meta"
    if main_meta.exists():
        for line in main_meta.read_text(encoding="utf-8").splitlines():
            if line.startswith("guid:"):
                guids["main"] = line.split(":", 1)[1].strip()
                break
    else:
        guids["main"] = new_guid()
        write_texture_meta(main_meta, guids["main"], max_size=1024)

    # Fix sprite rect if meta still points at old 599x600 sheet
    text = main_meta.read_text(encoding="utf-8")
    if "width: 599" in text or "spriteMode: 2" in text:
        # Simplify to Default texture (not multi-sprite) for Player icon use
        write_texture_meta(main_meta, guids["main"], max_size=1024, as_default=True)

    for name, key in (
        ("AdaptiveIconBackground.png", "adaptive_bg"),
        ("AdaptiveIconForeground.png", "adaptive_fg"),
    ):
        meta = ICON_DIR / f"{name}.meta"
        if meta.exists():
            for line in meta.read_text(encoding="utf-8").splitlines():
                if line.startswith("guid:"):
                    guids[key] = line.split(":", 1)[1].strip()
                    break
        else:
            guids[key] = new_guid()
            write_texture_meta(meta, guids[key], max_size=1024, as_default=True)

    print("icons:", guids)
    return guids


def center_crop_portrait(img: Image.Image, w: int = 1080, h: int = 1920) -> Image.Image:
    src = img.convert("RGBA")
    sw, sh = src.size
    target_ratio = w / h
    src_ratio = sw / sh
    if src_ratio > target_ratio:
        # too wide — crop sides
        new_w = int(sh * target_ratio)
        left = (sw - new_w) // 2
        src = src.crop((left, 0, left + new_w, sh))
    else:
        new_h = int(sw / target_ratio)
        top = (sh - new_h) // 2
        src = src.crop((0, top, sw, top + new_h))
    return src.resize((w, h), Image.Resampling.LANCZOS)


def make_portraits() -> None:
    PORTRAIT.mkdir(parents=True, exist_ok=True)
    posters = [
        "01_hero.png",
        "02_gameplay.png",
        "03_wisdom.png",
        "04_benefits.png",
        "05_progress.png",
    ]
    for name in posters:
        src = MARKETING / name
        if not src.exists():
            print("missing poster", src)
            continue
        out = PORTRAIT / name
        center_crop_portrait(Image.open(src)).save(out, optimize=True)
        print("portrait", out)


LEVEL_BG_FILES = [
    "image_1.jpeg",  # L1
    "image_2.jpeg",  # L2
    "image_3.jpeg",  # L3
    "image_4.jpg",  # L4
    "image_5.jpeg",  # L5
    "image_6.jpeg",  # L6
    "image_menu.jpeg",  # L7
    "image_2.jpeg",  # L8 recycle
    "image_4.jpg",  # L9 recycle
    "image_6.jpeg",  # L10 recycle
]


def read_guid(meta_path: Path) -> str:
    for line in meta_path.read_text(encoding="utf-8").splitlines():
        if line.startswith("guid:"):
            return line.split(":", 1)[1].strip()
    raise RuntimeError(f"no guid in {meta_path}")


def make_level_previews() -> None:
    PREVIEWS.mkdir(parents=True, exist_ok=True)
    for i, fname in enumerate(LEVEL_BG_FILES, start=1):
        src = MEDITATION / fname
        img = Image.open(src).convert("RGB")
        # square-ish portrait crop for row thumb
        w, h = img.size
        side = min(w, h)
        left = (w - side) // 2
        top = int((h - side) * 0.25)
        crop = img.crop((left, top, left + side, top + side)).resize((256, 256), Image.Resampling.LANCZOS)
        out = PREVIEWS / f"level{i}.jpg"
        crop.save(out, quality=85, optimize=True)
        meta = out.with_suffix(".jpg.meta")
        if not meta.exists():
            write_texture_meta(meta, new_guid(), max_size=256, as_default=True)
        print("preview", out)


def duplicate_levels() -> list[tuple[int, str, str]]:
    """Copy Level5 -> Level6..10 with distinct backgrounds. Returns (num, scene_guid, bg_guid)."""
    template = (SCENES / "Level5.unity").read_text(encoding="utf-8")
    # Level5 uses image_5 guid
    old_bg = read_guid(MEDITATION / "image_5.jpeg.meta")
    results = []
    for level in range(6, 11):
        bg_file = LEVEL_BG_FILES[level - 1]
        bg_guid = read_guid(MEDITATION / f"{bg_file}.meta")
        scene_path = SCENES / f"Level{level}.unity"
        scene_meta = SCENES / f"Level{level}.unity.meta"
        if scene_meta.exists():
            scene_guid = read_guid(scene_meta)
        else:
            scene_guid = new_guid()
            write_scene_meta(scene_meta, scene_guid)
        content = template.replace(old_bg, bg_guid)
        # Also rename any Level5 string refs if present
        content = content.replace("Level5", f"Level{level}")
        scene_path.write_text(content, encoding="utf-8")
        results.append((level, scene_guid, bg_guid))
        print(f"Level{level}: scene={scene_guid} bg={bg_file} ({bg_guid})")
    return results


def main() -> None:
    guids = ensure_icons()
    make_portraits()
    make_level_previews()
    levels = duplicate_levels()
    # Write a small sidecar for ProjectSettings patching
    sidecar = ROOT / "Tools" / "_icon_guids.txt"
    lines = [f"{k}={v}" for k, v in guids.items()]
    for num, scene_guid, bg_guid in levels:
        lines.append(f"level{num}_scene={scene_guid}")
        lines.append(f"level{num}_bg={bg_guid}")
    sidecar.write_text("\n".join(lines) + "\n", encoding="utf-8")
    print("wrote", sidecar)


if __name__ == "__main__":
    main()
