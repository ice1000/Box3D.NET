"""Locations used by the converter. Override with environment variables.

B3_SRC   the box3d checkout (default: a `box3d` folder next to Box3D.NET)
B3_WORK  scratch folder for the preprocessed sources and the AST cache (about 400 MB, default: .work)
"""
import os
HERE=os.path.dirname(os.path.abspath(__file__)).replace('\\','/')
ROOT=os.path.dirname(os.path.dirname(HERE))
SRC=os.environ.get('B3_SRC',os.path.dirname(ROOT)+'/box3d').replace('\\','/')
WORK=os.environ.get('B3_WORK',HERE+'/.work').replace('\\','/')
