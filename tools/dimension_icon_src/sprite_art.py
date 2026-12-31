"""Shared pixel-grid drawing tools for the mod's transparent UI sprites."""
from PIL import Image, ImageDraw, ImageFilter, ImageOps

INK = '#100f24'
WHITE = '#fffde5'


class Sprite:
    def __init__(self, size=64):
        self.image = Image.new('RGBA', (size, size))
        self.draw = ImageDraw.Draw(self.image)

    def poly(self, color, *points):
        self.draw.polygon(points, fill=color)

    def line(self, color, width, *points):
        self.draw.line(points, fill=color, width=width, joint='curve')

    def rect(self, color, x, y, w, h):
        self.draw.rectangle((x, y, x + w - 1, y + h - 1), fill=color)

    def oval(self, color, x, y, rx, ry):
        self.draw.ellipse((x-rx, y-ry, x+rx, y+ry), fill=color)

    def star(self, x, y, r, color=WHITE):
        self.rect(color, x, y-r, 1, r*2+1)
        self.rect(color, x-r, y, r*2+1, 1)
        if r >= 3:
            self.rect(color, x-1, y-1, 3, 3)
            self.rect(WHITE, x, y, 1, 1)

    def outlined(self, width=1):
        result = Image.new('RGBA', self.image.size, INK)
        result.putalpha(self.image.getchannel('A').filter(ImageFilter.MaxFilter(2*width+1)))
        result.alpha_composite(self.image)
        return result

    def stone(self):
        gray = ImageOps.grayscale(self.image)
        tinted = ImageOps.colorize(gray, '#19172e', '#ede7d6', '#8286a1').convert('RGBA')
        tinted.putalpha(self.image.getchannel('A'))
        self.image.paste(tinted)
