#!/bin/bash
set -euo pipefail

rm -rf TreeViewer_setup/*
mkdir -p TreeViewer_setup/TreeViewer-Linux-x64

cp -r ../../Release/Linux-x64/* TreeViewer_setup/TreeViewer-Linux-x64/
cp Licence.rtf TreeViewer_setup/TreeViewer-Linux-x64/

rm -f TreeViewer_setup/TreeViewer-Linux-x64/*.pdb

chmod +x TreeViewer_setup/TreeViewer-Linux-x64/TreeViewer TreeViewer_setup/TreeViewer-Linux-x64/TreeViewerCommandLine TreeViewer_setup/TreeViewer-Linux-x64/DebuggerClient

cd TreeViewer_setup

tar -czf TreeViewer-Linux-x64.tar.gz TreeViewer-Linux-x64/

mv TreeViewer-Linux-x64.tar.gz ../

cd ..

cp TreeViewer_setup.sh Licence.txt ../../NOTICE.txt ../../THIRD-PARTY-NOTICES.txt TreeViewer_setup/

makeself-2.4.0/makeself.sh TreeViewer_setup TreeViewer-Linux-x64.run "TreeViewer" ./TreeViewer_setup.sh

rm -rf TreeViewer_setup/*